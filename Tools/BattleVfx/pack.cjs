const fs = require('node:fs');
const path = require('node:path');
const { PNG } = require('../ArtSlicer/node_modules/pngjs');

const root = path.resolve(__dirname, '../..');
const sourceRoot = path.join(root, 'ArtSource/BattleVfx');
const atlasRoot = path.join(root, 'Assets/CatTanks/Resources/BattleVFX');
const previewRoot = path.join(root, 'Captures/BattleVfx');
const cellSize = 256;
const rgba = { colorType: 6, inputColorType: 6, bitDepth: 8 };

const groups = {
  projectiles: {
    columns: 4,
    names: 'bullet shell pellet fireball mortar bomb plasma gravity ice poison saw drill claw crystal energybolt spikeball'.split(' '),
    widths: [40, 56, 26, 64, 54, 54, 52, 56, 58, 48, 56, 52, 60, 50, 44, 44],
  },
  impacts: {
    columns: 8,
    names: 'hit-metal blast fire-hit ice-shatter poison-splash plasma-burst electric-zap gravity-implode slash web-splat death-poof dust-puff muzzle-gun muzzle-cannon muzzle-energy portal'.split(' '),
  },
  markers: {
    columns: 4,
    names: 'stun-star frost poison burn daze warning charge rage armor heal-plus rally coin cage moon-cage web-ball kamikaze-cat'.split(' '),
    widths: [30, 40, 40, 40, 48, 56, 60, 40, 40, 32, 44, 34, 70, 70, 46, 110],
  },
  particles: {
    columns: 4,
    names: 'smoke-1 smoke-2 smoke-3 smoke-4 casing dust-a dust-b ember ice-shard bubble plasma-spark star hex-shard exhaust rubble hit-spark'.split(' '),
    widths: [30, 50, 47, 35, 16, 26, 26, 20, 22, 18, 20, 20, 26, 46, 22, 24],
  },
};
const baseGroups = ['projectiles', 'impacts', 'markers'];
const centeredRotation = new Set(['saw', 'gravity', 'daze']);

function frameNames(group) {
  return groups[group].names.flatMap(name => group === 'impacts'
    ? [1, 2, 3, 4].map(frame => name + '-' + frame)
    : [name]);
}

function blank(width, height) {
  return new PNG({ width, height, ...rgba, fill: true });
}

function read(file) {
  return PNG.sync.read(fs.readFileSync(file));
}

function save(file, image) {
  fs.mkdirSync(path.dirname(file), { recursive: true });
  fs.writeFileSync(file, PNG.sync.write(image, rgba), { flag: 'wx' });
}

function region(image, left, top, width, height) {
  const result = blank(width, height);
  PNG.bitblt(image, result, left, top, width, height, 0, 0);
  return result;
}

function measure(image) {
  let left = image.width;
  let top = image.height;
  let right = 0;
  let bottom = 0;
  let area = 0;
  for (let y = 0; y < image.height; y++) {
    for (let x = 0; x < image.width; x++) {
      const alpha = image.data[(y * image.width + x) * 4 + 3];
      if (!alpha) continue;
      left = Math.min(left, x);
      right = Math.max(right, x + 1);
      top = Math.min(top, y);
      bottom = Math.max(bottom, y + 1);
      area += alpha / 255;
    }
  }
  return { left, top, right, bottom, width: right - left, height: bottom - top, area };
}

function trim(image) {
  const { left, top, width, height, area } = measure(image);
  if (!area) throw new Error('Empty sprite');
  return region(image, left, top, width, height);
}

function cleanAlpha(image, removePaleMatte) {
  const { width, height, data } = image;
  for (let index = 0; index < data.length; index += 4) {
    const alpha = data[index + 3];
    const light = Math.max(data[index], data[index + 1], data[index + 2]);
    const dark = Math.min(data[index], data[index + 1], data[index + 2]);
    const matte = removePaleMatte && alpha < 235 && light >= 100 && light - dark <= 16;
    data[index + 3] = matte ? 0 : Math.min(255, Math.max(0, Math.round((alpha - 12) * 255 / 236)));
    if (!data[index + 3]) data.fill(0, index, index + 4);
  }

  const visited = new Uint8Array(width * height);
  const queue = new Int32Array(width * height);
  const islands = [];
  for (let pixel = 0; pixel < visited.length; pixel++) {
    if (visited[pixel] || !data[pixel * 4 + 3]) continue;
    let tail = 1;
    let area = 0;
    queue[0] = pixel;
    visited[pixel] = 1;
    for (let head = 0; head < tail; head++) {
      const current = queue[head];
      const x = current % width;
      const y = Math.floor(current / width);
      area += data[current * 4 + 3] / 255;
      for (let row = Math.max(0, y - 1); row <= Math.min(height - 1, y + 1); row++) {
        for (let col = Math.max(0, x - 1); col <= Math.min(width - 1, x + 1); col++) {
          const next = row * width + col;
          if (visited[next] || !data[next * 4 + 3]) continue;
          visited[next] = 1;
          queue[tail++] = next;
        }
      }
    }
    islands.push({ area, pixels: queue.slice(0, tail) });
  }

  const minArea = Math.max(8, ...islands.map(({ area }) => area * 0.001));
  for (const { area, pixels } of islands) {
    if (area < minArea) {
      for (const pixel of pixels) data.fill(0, pixel * 4, pixel * 4 + 4);
    }
  }
  return image;
}

function extractSheet(file, columns, rows, outputNames, outputDirectory, xCuts, yCuts) {
  const sheet = read(file);
  const cuts = (length, count) => Array.from({ length: count + 1 }, (_, i) => Math.round(i * length / count));
  const x = xCuts ?? cuts(sheet.width, columns);
  const y = yCuts ?? cuts(sheet.height, rows);
  for (let slot = 0; slot < outputNames.length; slot++) {
    const name = outputNames[slot];
    if (name === '-') continue;
    const column = slot % columns;
    const row = Math.floor(slot / columns);
    const left = x[column];
    const top = y[row];
    const width = x[column + 1] - left;
    const height = y[row + 1] - top;
    const tile = cleanAlpha(region(sheet, left, top, width, height), name.startsWith('web-splat-'));
    const box = measure(tile);
    if (!box.area || box.left <= 1 || box.top <= 1 || box.right >= width - 1 || box.bottom >= height - 1) {
      console.warn('Inspect source crop for ' + name, box);
    }
    save(path.join(outputDirectory, name + '.png'), trim(tile));
  }
}

// Average pixel coverage in premultiplied alpha so transparent pixels leave no matte.
function resize(image, width, height) {
  const result = blank(width, height);
  const stepX = image.width / width;
  const stepY = image.height / height;
  for (let y = 0; y < height; y++) {
    const top = y * stepY;
    const bottom = Math.min(image.height, (y + 1) * stepY);
    for (let x = 0; x < width; x++) {
      const left = x * stepX;
      const right = Math.min(image.width, (x + 1) * stepX);
      let alpha = 0;
      const colors = [0, 0, 0];
      for (let row = Math.floor(top); row < Math.ceil(bottom); row++) {
        for (let col = Math.floor(left); col < Math.ceil(right); col++) {
          const index = (row * image.width + col) * 4;
          const weight = (Math.min(right, col + 1) - Math.max(left, col))
            * (Math.min(bottom, row + 1) - Math.max(top, row)) * image.data[index + 3];
          alpha += weight;
          for (let channel = 0; channel < 3; channel++) colors[channel] += image.data[index + channel] * weight;
        }
      }
      const target = (y * width + x) * 4;
      result.data[target + 3] = Math.round(alpha / (stepX * stepY));
      if (result.data[target + 3]) {
        for (let channel = 0; channel < 3; channel++) result.data[target + channel] = Math.round(colors[channel] / alpha);
      }
    }
  }
  return result;
}

function enforceHalfTurn(tile) {
  const { width, height, data } = tile;
  const pixels = width * height;
  for (let pixel = 0; pixel < pixels / 2; pixel++) {
    const opposite = pixels - pixel - 1;
    const distance = height / 2 - Math.floor(pixel / width);
    const alpha = data[pixel * 4 + 3];
    const opposingAlpha = data[opposite * 4 + 3];
    const mix = alpha === 255 && opposingAlpha === 255 ? Math.max(0, 1 - distance / 9) / 2 : 0;
    for (let channel = 0; channel < 4; channel++) {
      const left = pixel * 4 + channel;
      const right = opposite * 4 + channel;
      const value = Math.round(data[left] * (1 - mix) + data[right] * mix);
      data[left] = value;
      data[right] = value;
    }
  }
}

function muzzleEdgeY(sprite, startX = 0) {
  let total = 0;
  let moment = 0;
  for (let y = 0; y < sprite.height; y++) {
    for (let x = startX; x < Math.min(startX + 7, sprite.width); x++) {
      const alpha = sprite.data[(y * sprite.width + x) * 4 + 3];
      total += alpha;
      moment += alpha * y;
    }
  }
  return Math.round(moment / total);
}

function muzzleSpriteLeft(name) {
  const frame = Number(name.at(-1));
  return [32, 32, 40, 58][frame - 1];
}

function pasteTile(image, scale, name) {
  const tile = blank(cellSize, cellSize);
  const symmetric = centeredRotation.has(name);
  const width = Math.max(1, Math.round(image.width * scale));
  const height = Math.max(1, Math.round(image.height * scale));
  const sprite = trim(resize(image, symmetric ? width + width % 2 : width, symmetric ? height + height % 2 : height));
  const muzzle = name.startsWith('muzzle-');
  const left = muzzle ? muzzleSpriteLeft(name) : Math.floor((cellSize - sprite.width) / 2);
  let top = Math.floor((cellSize - sprite.height) / 2);
  if (name.startsWith('dust-puff-')) top = 128 - sprite.height;
  if (muzzle && /-[12]$/.test(name)) top = 128 - muzzleEdgeY(sprite);
  if (name.startsWith('muzzle-energy-')) {
    for (let i = 0; i < sprite.data.length; i += 4) {
      const gray = Math.round(sprite.data[i] * 0.2126 + sprite.data[i + 1] * 0.7152 + sprite.data[i + 2] * 0.0722);
      sprite.data.fill(gray, i, i + 3);
    }
  }
  PNG.bitblt(sprite, tile, 0, 0, sprite.width, sprite.height, left, top);
  if (symmetric) enforceHalfTurn(tile);
  return tile;
}

function imageScale(images, width, height) {
  return Math.min(...images.map(image => Math.min(width / image.width, height / image.height)));
}

function makeTiles(group, directory) {
  const names = frameNames(group);
  const images = names.map(name => trim(read(path.join(directory, group, name + '.png'))));
  if (group !== 'impacts') {
    return images.map((image, i) => pasteTile(image, imageScale([image], 216, 216), names[i]));
  }
  return groups.impacts.names.flatMap((name, index) => {
    const frames = images.slice(index * 4, index * 4 + 4);
    const scale = name.startsWith('muzzle-')
      ? Math.min(...frames.map((frame, i) => imageScale([frame], 236 - muzzleSpriteLeft(names[index * 4 + i]), 216)))
      : imageScale(frames, 216, name === 'dust-puff' ? 104 : 216);
    return frames.map((frame, i) => pasteTile(frame, scale, names[index * 4 + i]));
  });
}

function composite(target, sprite, left, top) {
  for (let y = 0; y < sprite.height; y++) {
    for (let x = 0; x < sprite.width; x++) {
      const source = (y * sprite.width + x) * 4;
      const dest = ((y + top) * target.width + x + left) * 4;
      const opacity = sprite.data[source + 3] / 255;
      for (let channel = 0; channel < 3; channel++) {
        target.data[dest + channel] = Math.round(sprite.data[source + channel] * opacity + target.data[dest + channel] * (1 - opacity));
      }
    }
  }
}

function preview(group, tiles, background) {
  const { columns, widths } = groups[group];
  const stepX = 152;
  const stepY = 274;
  const padding = 20;
  const sheet = blank(columns * stepX + padding * 2, columns * stepY + padding * 2);
  sheet.data.fill(Buffer.from([...background, 255]));
  for (let i = 0; i < tiles.length; i++) {
    const tile = tiles[i];
    const left = padding + (i % columns) * stepX;
    const top = padding + Math.floor(i / columns) * stepY;
    composite(sheet, resize(tile, 144, 144), left + 4, top);
    if (group === 'impacts') {
      composite(sheet, resize(tile, 120, 120), left + 16, top + 148);
    } else {
      const sprite = trim(tile);
      const width = widths[i];
      const height = Math.round(sprite.height * width / sprite.width);
      const actual = resize(sprite, width, height);
      composite(sheet, actual, left + Math.floor((stepX - width) / 2), top + 204 - Math.floor(height / 2));
    }
  }
  return sheet;
}

function verify(group, atlas) {
  const { columns } = groups[group];
  if (atlas.width !== columns * cellSize || atlas.height !== columns * cellSize || atlas.colorType !== 6 || atlas.depth !== 8) {
    throw new Error('Invalid PNG dimensions or format for ' + group);
  }
  const names = frameNames(group);
  const areas = [];
  for (let i = 0; i < names.length; i++) {
    const name = names[i];
    const tile = region(atlas, i % columns * cellSize, Math.floor(i / columns) * cellSize, cellSize, cellSize);
    const box = measure(tile);
    if (!box.area || box.left < 16 || box.top < 16 || box.right > 240 || box.bottom > 240) {
      throw new Error('Empty cell or invalid transparent border: ' + group + '/' + name);
    }
    if (name.startsWith('dust-puff-') && box.bottom !== 128) throw new Error('Incorrect dust baseline: ' + name);
    if (name.startsWith('muzzle-') && box.left !== muzzleSpriteLeft(name)) throw new Error('Incorrect muzzle X placement: ' + name);
    if (name.startsWith('muzzle-') && /-[12]$/.test(name) && muzzleEdgeY(tile, 32) !== 128) {
      throw new Error('Incorrect muzzle Y origin: ' + name);
    }
    if (centeredRotation.has(name)) {
      for (let pixel = 0; pixel < cellSize * cellSize / 2; pixel++) {
        const opposite = cellSize * cellSize - pixel - 1;
        if (tile.data.readUInt32LE(pixel * 4) !== tile.data.readUInt32LE(opposite * 4)) {
          throw new Error('Incorrect rotational symmetry: ' + name);
        }
      }
    }
    areas.push(box.area);
  }
  if (group === 'impacts') {
    for (let i = 0; i < areas.length; i += 4) {
      const ratio = areas[i + 3] / areas[i + 1];
      if (ratio >= 0.30) throw new Error('Final frame covers ' + (ratio * 100).toFixed(1) + '% of peak: ' + names[i]);
    }
  }
  console.log(group + ': ' + atlas.width + 'x' + atlas.height + ' RGBA8, ' + names.length + ' cells validated');
}

function pack(directory, outputAtlas, outputPreview, light, groupNames = baseGroups) {
  for (const group of groupNames) {
    const outputs = [path.join(outputAtlas, group + '.png'), path.join(outputPreview, 'preview-' + group + '.png')];
    const existing = outputs.find(file => fs.existsSync(file));
    if (existing) throw new Error('Output already exists: ' + existing);
  }
  const sheets = groupNames.map(group => {
    const { columns } = groups[group];
    const atlas = blank(cellSize * columns, cellSize * columns);
    const tiles = makeTiles(group, directory);
    tiles.forEach((tile, i) => PNG.bitblt(tile, atlas, 0, 0, cellSize, cellSize,
      i % columns * cellSize, Math.floor(i / columns) * cellSize));
    verify(group, PNG.sync.read(PNG.sync.write(atlas, rgba)));
    return { group, atlas, tiles };
  });
  for (const { group, atlas, tiles } of sheets) {
    save(path.join(outputAtlas, group + '.png'), atlas);
    save(path.join(outputPreview, 'preview-' + group + '.png'), preview(group, tiles, light ? [242, 241, 235] : [28, 33, 71]));
  }
}

const beamWidth = 1024;
const beamHeight = 128;
const beamMargin = 10;
const beamCenter = beamHeight / 2;
const beams = [
  ['ion-a', 'ion', 84],
  ['ion-b', 'ion', 84],
  ['sniper', 'tracer', 22],
  ['bolt-a', 'bolt', 70],
  ['bolt-b', 'bolt', 70],
  ['bolt-c', 'bolt', 70],
  ['orbital-a', 'orbital', 120],
  ['orbital-b', 'orbital', 120],
];
const beamPalettes = {
  ion: [[27, 22, 48], [105, 239, 255], [255, 255, 255]],
  orbital: [[27, 22, 48], [135, 247, 255], [255, 255, 255], [0, 145, 183], [74, 226, 241]],
  bolt: [[181, 137, 233], [255, 241, 149], [255, 255, 255]],
  tracer: [[27, 22, 48], [255, 241, 149], [255, 255, 255]],
};

function pixelOffset(image, x, y) {
  return (y * image.width + x) * 4;
}

function beamColumnCenter(image, x) {
  let top = 0;
  let bottom = image.height - 1;
  while (top <= bottom && !image.data[pixelOffset(image, x, top) + 3]) top++;
  while (bottom >= top && !image.data[pixelOffset(image, x, bottom) + 3]) bottom--;
  if (top > bottom) throw new Error('Missing beam endpoint');
  return Math.round((top + bottom) / 2);
}

function tracerColor(red, green) {
  return red >= 140 && green >= 140;
}

function trimTracerCaps(image) {
  let first = image.width;
  let last = -1;
  for (let y = 0; y < image.height; y++) {
    for (let x = 0; x < image.width; x++) {
      const i = pixelOffset(image, x, y);
      if (image.data[i + 3] < 128 || !tracerColor(image.data[i], image.data[i + 1])) continue;
      first = Math.min(first, x);
      last = Math.max(last, x);
    }
  }
  if (last <= first) throw new Error('Tracer has no bright span');
  return trim(region(image, first, 0, last - first + 1, image.height));
}

function flattenBeamPalette(image, kind) {
  const palette = beamPalettes[kind];
  for (let y = 0; y < image.height; y++) {
    for (let x = 0; x < image.width; x++) {
      const i = pixelOffset(image, x, y);
      if (!image.data[i + 3]) continue;
      const [red, green, blue] = image.data.subarray(i, i + 3);
      let tone = 0;
      if (Math.min(red, green, blue) >= 223) {
        tone = 2;
      } else if (kind === 'bolt') {
        if (green > 178 && red >= blue) tone = 1;
      } else if (kind === 'tracer') {
        if (tracerColor(red, green)) tone = x >= image.width - 8 ? 2 : 1;
      } else if (kind === 'orbital') {
        if (green > 200 && blue > 215) {
          tone = red > 115 && red < 223 ? 4 : 1;
          if (red < 35 && y > image.height / 3 && y < image.height * 2 / 3) tone = 4;
        } else if (green > 92 && blue > 115) {
          tone = 3;
        }
      } else if (green > 135 && blue > 150) {
        tone = 1;
      }
      image.data.set(palette[tone], i);
      if (kind === 'tracer') {
        const fade = Math.min(1, x / (image.width * 0.65));
        image.data[i + 3] = Math.round(image.data[i + 3] * (0.38 + 0.62 * fade));
        if (!image.data[i + 3]) image.data.fill(0, i, i + 4);
      }
    }
  }
}

function smoothEdge(distance, span) {
  const t = Math.min(1, distance / span);
  return 1 - t * t * (3 - 2 * t);
}

function blendPixel(target, dest, source, first, second, mix) {
  const firstWeight = source[first + 3] * mix;
  const secondWeight = source[second + 3] * (1 - mix);
  const opacity = firstWeight + secondWeight;
  target[dest + 3] = Math.round(opacity);
  for (let c = 0; c < 3; c++) {
    target[dest + c] = target[dest + 3]
      ? Math.round((source[first + c] * firstWeight + source[second + c] * secondWeight) / opacity)
      : 0;
  }
}

function matchBeamEdges(strip) {
  // Fade the right seam into the raster profile at the left seam.
  const span = 24;
  for (let distance = 0; distance < span; distance++) {
    const mix = smoothEdge(distance, span);
    const x = beamWidth - distance - 1;
    for (let y = 0; y < beamHeight; y++) {
      const left = pixelOffset(strip, 0, y);
      const right = pixelOffset(strip, x, y);
      blendPixel(strip.data, right, strip.data, left, right, mix);
    }
  }
}

function isContinuousBeam(kind) {
  return kind === 'ion' || kind === 'orbital';
}

function makeBeamStrip(directory, [name, kind, thickness]) {
  const source = trim(read(path.join(directory, 'beams', name + '.png')));
  const sprite = kind === 'tracer' ? trimTracerCaps(source) : source;
  flattenBeamPalette(sprite, kind);
  // The orbital column reserves alpha gutters in the atlas and renders at 120 px.
  const height = Math.min(thickness, beamHeight - 2 * beamMargin);
  const scaled = resize(sprite, beamWidth, height);
  const strip = blank(beamWidth, beamHeight);
  const padded = blank(beamWidth, height + 2);
  PNG.bitblt(scaled, padded, 0, 0, beamWidth, height, 0, 1);
  const left = beamColumnCenter(scaled, 0);
  const right = beamColumnCenter(scaled, beamWidth - 1);
  const center = Math.floor(height / 2);
  for (let x = 0; x < beamWidth; x++) {
    const shift = (left - center) * smoothEdge(x, 64)
      + (right - center) * smoothEdge(beamWidth - x - 1, 64);
    for (let y = 0; y < beamHeight; y++) {
      const sample = y - beamCenter + center + shift + 1;
      const row = Math.floor(sample);
      if (row < 0 || row > height) continue;
      blendPixel(strip.data, pixelOffset(strip, x, y), padded.data,
        pixelOffset(padded, x, row + 1), pixelOffset(padded, x, row), sample - row);
    }
  }
  if (isContinuousBeam(kind)) matchBeamEdges(strip);
  return strip;
}

function stretchBeamPreview(sprite) {
  const stretched = blank(sprite.width * 3, sprite.height);
  for (let y = 0; y < stretched.height; y++) {
    for (let x = 0; x < stretched.width; x++) {
      const sample = Math.min(sprite.width - 1, Math.max(0, (x + 0.5) / 3 - 0.5));
      const col = Math.floor(sample);
      const next = Math.min(sprite.width - 1, col + 1);
      blendPixel(stretched.data, pixelOffset(stretched, x, y), sprite.data,
        pixelOffset(sprite, next, y), pixelOffset(sprite, col, y), sample - col);
    }
  }
  return stretched;
}

function previewBeams(strips, background) {
  const padding = 24;
  const rowHeight = beamHeight + padding;
  const sheet = blank(beamWidth * 4 + padding * 3, rowHeight * strips.length + padding);
  sheet.data.fill(Buffer.from([...background, 255]));
  strips.forEach((strip, index) => {
    const top = padding + index * rowHeight;
    const thickness = beams[index][2];
    composite(sheet, strip, padding, top);
    const box = measure(strip);
    const ink = region(strip, 0, box.top, beamWidth, box.height);
    const display = stretchBeamPreview(resize(ink, beamWidth, thickness));
    const center = Math.round((beamCenter - box.top) * thickness / box.height);
    composite(sheet, display, beamWidth + padding * 2, top + beamCenter - center);
  });
  return sheet;
}

function verifyBeams(atlas) {
  const height = beamHeight * beams.length;
  if (atlas.width !== beamWidth || atlas.height !== height || atlas.colorType !== 6 || atlas.depth !== 8) {
    throw new Error('Invalid PNG dimensions or format for beams');
  }
  beams.forEach(([name, kind], index) => {
    const strip = region(atlas, 0, index * beamHeight, beamWidth, beamHeight);
    const box = measure(strip);
    if (!box.area || box.top < beamMargin || box.bottom > beamHeight - beamMargin) {
      throw new Error('Empty beam or invalid transparent gutter: ' + name);
    }
    if (kind === 'ion' && (box.height > 90 || box.top < 18 || box.bottom > beamHeight - 18)) {
      throw new Error('Ion beam exceeds its transparent gutter: ' + name);
    }
    const lastX = beamWidth - 1;
    for (const x of [0, lastX]) {
      if (beamColumnCenter(strip, x) !== beamCenter || !strip.data[pixelOffset(strip, x, beamCenter) + 3]) {
        throw new Error('Beam endpoint is off center: ' + name);
      }
    }
    if (isContinuousBeam(kind)) {
      for (let y = 0; y < beamHeight; y++) {
        if (strip.data.readUInt32LE(pixelOffset(strip, 0, y)) !== strip.data.readUInt32LE(pixelOffset(strip, lastX, y))) {
          throw new Error('Mismatched beam seam: ' + name);
        }
      }
    }
  });
  console.log('beams: ' + beamWidth + 'x' + height + ' RGBA8, ' + beams.length + ' strips validated');
}

function packBeams(directory, outputAtlas, outputPreview, light) {
  const atlasPath = path.join(outputAtlas, 'beams.png');
  const previewPath = path.join(outputPreview, 'preview-beams.png');
  const existing = [atlasPath, previewPath].find(file => fs.existsSync(file));
  if (existing) throw new Error('Output already exists: ' + existing);
  const strips = beams.map(spec => makeBeamStrip(directory, spec));
  const atlas = blank(beamWidth, beamHeight * strips.length);
  strips.forEach((strip, index) => PNG.bitblt(strip, atlas, 0, 0, beamWidth, beamHeight, 0, index * beamHeight));
  verifyBeams(PNG.sync.read(PNG.sync.write(atlas, rgba)));
  const comparison = previewBeams(strips, light ? [242, 241, 235] : [28, 33, 71]);
  save(atlasPath, atlas);
  save(previewPath, comparison);
}

const particleSize = 128;
const smokeSizes = [65, 108, 102, 75];
const shieldSize = 512;
const shieldMargin = 12;

function verifyRgba(image, size, name) {
  if (image.width !== size || image.height !== size || image.colorType !== 6 || image.depth !== 8) {
    throw new Error('Invalid PNG dimensions or format for ' + name);
  }
}

function verifyParticles(atlas) {
  const { columns, names } = groups.particles;
  verifyRgba(atlas, particleSize * columns, 'particles');
  names.forEach((name, index) => {
    const tile = region(atlas, index % columns * particleSize,
      Math.floor(index / columns) * particleSize, particleSize, particleSize);
    const box = measure(tile);
    // Checking all four margins also checks the corner pixels.
    if (!box.area || box.left < 10 || box.top < 10 || box.right > 118 || box.bottom > 118) {
      throw new Error('Empty particle cell or invalid transparent border: ' + name);
    }
  });
  console.log('particles: 512x512 RGBA8, 16 cells validated');
}

function packParticles(directory, outputAtlas, outputPreview, light) {
  const { columns, names, widths } = groups.particles;
  const sources = names.map(name => trim(read(path.join(directory, 'particles', name + '.png'))));
  const atlas = blank(particleSize * columns, particleSize * columns);
  const padding = 20;
  const stepY = 192;
  const comparison = blank(atlas.width + padding * 2, stepY * columns + padding * 2);
  comparison.data.fill(Buffer.from([...(light ? [242, 241, 235] : [28, 33, 71]), 255]));
  sources.forEach((source, index) => {
    const fit = smokeSizes[index] ?? 108;
    const scale = imageScale([source], fit, fit);
    const sprite = resize(source, Math.round(source.width * scale), Math.round(source.height * scale));
    const left = index % columns * particleSize;
    const row = Math.floor(index / columns);
    const spriteLeft = Math.floor((particleSize - sprite.width) / 2);
    const spriteTop = Math.floor((particleSize - sprite.height) / 2);
    PNG.bitblt(sprite, atlas, 0, 0, sprite.width, sprite.height,
      left + spriteLeft, row * particleSize + spriteTop);
    composite(comparison, sprite, left + padding + spriteLeft, row * stepY + padding + spriteTop);

    const displayScale = widths[index] / (index < smokeSizes.length
      ? Math.max(sprite.width, sprite.height) : sprite.width);
    const actual = resize(sprite, Math.max(1, Math.round(sprite.width * displayScale)),
      Math.max(1, Math.round(sprite.height * displayScale)));
    composite(comparison, actual, left + padding + Math.floor((particleSize - actual.width) / 2),
      row * stepY + padding + 154 - Math.floor(actual.height / 2));
  });
  verifyParticles(PNG.sync.read(PNG.sync.write(atlas, rgba)));
  save(path.join(outputAtlas, 'particles.png'), atlas);
  save(path.join(outputPreview, 'preview-particles.png'), comparison);
}

function shieldHoleCount(atlas) {
  const { width, height, data } = atlas;
  const visited = new Uint8Array(width * height);
  const queue = new Int32Array(visited.length);
  let holes = 0;
  for (let first = 0; first < visited.length; first++) {
    if (visited[first] || data[first * 4 + 3] >= 128) continue;
    let tail = 1;
    let sumX = 0;
    let sumY = 0;
    queue[0] = first;
    visited[first] = 1;
    for (let head = 0; head < tail; head++) {
      const pixel = queue[head];
      const x = pixel % width;
      const y = Math.floor(pixel / width);
      sumX += x;
      sumY += y;
      const neighbors = [];
      if (x > 0) neighbors.push(pixel - 1);
      if (x + 1 < width) neighbors.push(pixel + 1);
      if (y > 0) neighbors.push(pixel - width);
      if (y + 1 < height) neighbors.push(pixel + width);
      for (const next of neighbors) {
        if (visited[next] || data[next * 4 + 3] >= 128) continue;
        visited[next] = 1;
        queue[tail++] = next;
      }
    }
    // Ignore the exterior (connected to pixel zero) and tiny antialias pockets.
    if (first === 0 || tail < 100) continue;
    const center = pixelOffset(atlas, Math.round(sumX / tail), Math.round(sumY / tail));
    if (data[center + 3] !== 0) throw new Error('Shield cell center has nonzero alpha');
    holes++;
  }
  return holes;
}

function verifyShield(atlas) {
  verifyRgba(atlas, shieldSize, 'shield');
  const box = measure(atlas);
  if (!box.area || box.width !== box.height || box.left < shieldMargin || box.top < shieldMargin ||
      box.right > shieldSize - shieldMargin || box.bottom > shieldSize - shieldMargin) {
    throw new Error('Empty, non-circular, or invalid transparent border for shield');
  }
  const holes = shieldHoleCount(atlas);
  if (holes < 20) throw new Error('Shield honeycomb has too few transparent cells: ' + holes);
  console.log('shield: 512x512 RGBA8, ' + holes + ' transparent cell centers validated');
}

function packShield(directory, outputAtlas, outputPreview, light) {
  const source = trim(read(path.join(directory, 'shield', 'shield.png')));
  const maxSize = shieldSize - 2 * shieldMargin;
  const art = resize(source, maxSize, maxSize);
  const atlas = blank(shieldSize, shieldSize);
  PNG.bitblt(art, atlas, 0, 0, art.width, art.height,
    shieldMargin, shieldMargin);
  verifyShield(PNG.sync.read(PNG.sync.write(atlas, rgba)));

  const padding = 24;
  const ellipseWidth = 410;
  const ellipseHeight = 660;
  const comparison = blank(shieldSize + ellipseWidth + padding * 3, ellipseHeight + padding * 2);
  comparison.data.fill(Buffer.from([...(light ? [242, 241, 235] : [28, 33, 71]), 255]));
  const panel = blank(ellipseWidth, ellipseHeight);
  panel.data.fill(Buffer.from([111, 74, 127, 255]));
  composite(comparison, atlas, padding, padding + (ellipseHeight - shieldSize) / 2);
  composite(comparison, panel, shieldSize + 2 * padding, padding);
  composite(comparison, resize(atlas, ellipseWidth, ellipseHeight), shieldSize + 2 * padding, padding);
  save(path.join(outputAtlas, 'shield.png'), atlas);
  save(path.join(outputPreview, 'preview-shield.png'), comparison);
}

const [mode, ...args] = process.argv.slice(2);
if (mode === 'extract') {
  const [file, group, start, outputDirectory = sourceRoot] = args;
  const [xSource, ySource] = args.slice(4);
  const positionList = value => value?.split(',').map(Number);
  extractSheet(file, 4, 4, frameNames(group).slice(Number(start), Number(start) + 16), path.join(outputDirectory, group),
    positionList(xSource), positionList(ySource));
} else if (mode === 'extract-grid') {
  const [file, xSource, ySource, outputDirectory, ...names] = args;
  const x = xSource.split(',').map(Number);
  const y = ySource.split(',').map(Number);
  extractSheet(file, x.length - 1, y.length - 1, names, outputDirectory, x, y);
} else if (mode === 'verify') {
  const [outputAtlas = atlasRoot] = args;
  for (const group of baseGroups) verify(group, read(path.join(outputAtlas, group + '.png')));
  const beamAtlas = path.join(outputAtlas, 'beams.png');
  if (fs.existsSync(beamAtlas)) verifyBeams(read(beamAtlas));
  const particleAtlas = path.join(outputAtlas, 'particles.png');
  const shieldAtlas = path.join(outputAtlas, 'shield.png');
  if (fs.existsSync(particleAtlas)) verifyParticles(read(particleAtlas));
  if (fs.existsSync(shieldAtlas)) verifyShield(read(shieldAtlas));
} else if (mode === 'verify-beams') {
  const [outputAtlas = atlasRoot] = args;
  verifyBeams(read(path.join(outputAtlas, 'beams.png')));
} else if (mode === 'pack-beams') {
  const [directory = sourceRoot, outputAtlas = atlasRoot, outputPreview = previewRoot, qa] = args;
  packBeams(directory, outputAtlas, outputPreview, qa === 'light');
} else if (mode === 'pack-markers' || mode === 'pack-particles' || mode === 'pack-shield') {
  const [directory = sourceRoot, outputAtlas = atlasRoot, outputPreview = previewRoot, qa] = args;
  const outputName = mode.slice('pack-'.length);
  const existing = [path.join(outputAtlas, outputName + '.png'),
    path.join(outputPreview, 'preview-' + outputName + '.png')].find(file => fs.existsSync(file));
  if (existing) throw new Error('Output already exists: ' + existing);
  if (mode === 'pack-markers') pack(directory, outputAtlas, outputPreview, qa === 'light', ['markers']);
  if (mode === 'pack-particles') packParticles(directory, outputAtlas, outputPreview, qa === 'light');
  if (mode === 'pack-shield') packShield(directory, outputAtlas, outputPreview, qa === 'light');
} else if (mode === 'pack' || !mode) {
  const [directory = sourceRoot, outputAtlas = atlasRoot, outputPreview = previewRoot, qa] = args;
  pack(directory, outputAtlas, outputPreview, qa === 'light');
} else {
  throw new Error('Use pack, pack-beams, pack-markers, pack-particles, or pack-shield [sources atlas previews [light]], verify or verify-beams [atlas], extract sheet group start [sources [xCuts yCuts]], or extract-grid sheet xCuts yCuts destination names...');
}
