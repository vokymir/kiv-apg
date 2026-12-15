// Benchmark results from
//   ../edgebreaker/src/ebk/test_all_meshes/run_1797262231.jsonl
//   (analysis in superlog70)
//
// Only files where both external EBK and Draco succeeded (25 049 of them),
// bucketed by input .obj size. Times are medians per file (EBK = external
// process, same conditions as Draco); sizes are aggregated ratios
// (sum of encoded bytes / sum of source bytes inside the bucket).

#let gold = rgb(201, 151, 0)

#let czech(s) = s.replace(".", ",")

#let fmt-n(n) = {
  let s = str(n)
  let parts = ()
  let i = s.len()
  while i > 0 {
    let j = calc.max(0, i - 3)
    parts.insert(0, s.slice(j, i))
    i = j
  }
  parts.join("\u{2009}")
}

#let fmt-pct(x) = czech(str(calc.round(x, digits: 1))) + " %"

// input in microseconds, output with a unit that fits
#let fmt-time(us) = {
  if us < 1000 {
    return fmt-n(int(calc.round(us))) + " µs"
  }
  if us < 1000000 {
    let v = us / 1000
    let d = if v < 10 { 2 } else if v < 100 { 1 } else { 0 }
    return czech(str(calc.round(v, digits: d))) + " ms"
  }
  let v = us / 1000000
  return czech(str(calc.round(v, digits: 2))) + " s"
}

// ---- data ---------------------------------------------------------------

#let bench = (
  (
    label: "≤ 1 KiB",
    n: 1595,
    kib: 0.5,
    raw: 32.480,
    delta: 29.826,
    draco: 21.152,
    enc_ebk: 1013.0,
    enc_draco: 1567.8,
    dec_ebk: 669.9,
    dec_draco: 1295.7,
  ),
  (
    label: "≤ 10 KiB",
    n: 3353,
    kib: 5.3,
    raw: 19.660,
    delta: 14.866,
    draco: 7.074,
    enc_ebk: 3460.3,
    enc_draco: 2159.9,
    dec_ebk: 941.1,
    dec_draco: 1380.1,
  ),
  (
    label: "≤ 100 KiB",
    n: 13702,
    kib: 34.7,
    raw: 17.531,
    delta: 11.798,
    draco: 4.678,
    enc_ebk: 15437.7,
    enc_draco: 3075.8,
    dec_ebk: 2188.5,
    dec_draco: 1571.8,
  ),
  (
    label: "≤ 1 MiB",
    n: 5072,
    kib: 234.3,
    raw: 13.296,
    delta: 7.145,
    draco: 4.218,
    enc_ebk: 89693.1,
    enc_draco: 10712.5,
    dec_ebk: 9867.5,
    dec_draco: 3334.2,
  ),
  (
    label: "≤ 10 MiB",
    n: 1137,
    kib: 2578.9,
    raw: 11.032,
    delta: 5.469,
    draco: 3.336,
    enc_ebk: 864208.3,
    enc_draco: 86125.9,
    dec_ebk: 87917.9,
    dec_draco: 20613.8,
  ),
  (
    label: "> 10 MiB",
    n: 190,
    kib: 25672.2,
    raw: 10.141,
    delta: 4.237,
    draco: 2.309,
    enc_ebk: 7759101.4,
    enc_draco: 729949.6,
    dec_ebk: 717145.1,
    dec_draco: 139428.9,
  ),
)

// ---- shared table bits --------------------------------------------------

#let cell-inset = (x: 7pt, y: 4pt)

#let bucket-cell(r) = [
  #r.label
  #text(size: 0.78em, fill: gray)[(#fmt-n(r.n))]
]

#let heat(v, lo, hi) = {
  let t = if hi > lo { (v - lo) / (hi - lo) } else { 0.0 }
  gold.lighten(11% + 82% * calc.clamp(t, 0, 1))
}

// best value in the row is nearly white, worst is saturated gold
#let group-heat(row, key, keys) = {
  let vals = keys.map(k => row.at(k))
  heat(row.at(key), calc.min(..vals), calc.max(..vals))
}

#let header-cell(body) = text(weight: "bold", body)

#let size-table(color: false) = table(
  columns: (auto, auto, auto, auto),
  inset: cell-inset,
  align: (left, right, right, right),
  stroke: none,
  table.header(
    table.cell(align: left)[#header-cell[velikost vstupu]],
    table.cell[#header-cell[RAW]],
    table.cell[#header-cell[DP]],
    table.cell[#header-cell[Draco]],
  ),
  table.hline(stroke: 0.8pt + black),
  ..bench
    .enumerate()
    .map(((i, r)) => {
      let zebra = if not color and calc.rem(i, 2) == 1 { luma(249) } else { none }
      let keys = ("raw", "delta", "draco")
      (
        table.cell(fill: zebra)[#bucket-cell(r)],
        table.cell(
          fill: if color { group-heat(r, "raw", keys) } else { zebra },
        )[#fmt-pct(r.raw)],
        table.cell(
          fill: if color { group-heat(r, "delta", keys) } else { zebra },
        )[#fmt-pct(r.delta)],
        table.cell(
          fill: if color { group-heat(r, "draco", keys) } else { zebra },
        )[#fmt-pct(r.draco)],
      )
    })
    .flatten(),
)

#let time-table(color: false) = table(
  columns: (auto, auto, auto, auto, auto),
  inset: cell-inset,
  align: (left, right, right, right, right),
  stroke: none,
  table.header(
    table.cell(colspan: 1, rowspan: 2, align: bottom + left)[#header-cell[velikost vstupu]],
    table.cell(colspan: 2, align: center)[#header-cell[komprese]],
    table.cell(colspan: 2, align: center)[#header-cell[dekomprese]],
    table.cell[#header-cell[EBK]],
    table.cell[#header-cell[Draco]],
    table.cell[#header-cell[EBK]],
    table.cell[#header-cell[Draco]],
  ),
  table.hline(stroke: 0.8pt + black),
  ..bench
    .enumerate()
    .map(((i, r)) => {
      let zebra = if not color and calc.rem(i, 2) == 1 { luma(249) } else { none }
      let ek = ("enc_ebk", "enc_draco")
      let dk = ("dec_ebk", "dec_draco")
      (
        table.cell(fill: zebra)[#bucket-cell(r)],
        table.cell(
          fill: if color { group-heat(r, "enc_ebk", ek) } else { zebra },
        )[#fmt-time(r.enc_ebk)],
        table.cell(
          fill: if color { group-heat(r, "enc_draco", ek) } else { zebra },
        )[#fmt-time(r.enc_draco)],
        table.cell(
          fill: if color { group-heat(r, "dec_ebk", dk) } else { zebra },
        )[#fmt-time(r.dec_ebk)],
        table.cell(
          fill: if color { group-heat(r, "dec_draco", dk) } else { zebra },
        )[#fmt-time(r.dec_draco)],
      )
    })
    .flatten(),
)

#let heat-legend() = grid(
  columns: 2,
  column-gutter: 10pt,
  align: horizon,
  rect(width: 130pt, height: 9pt, fill: gradient.linear(gold.lighten(93%), gold.lighten(11%))),
  text(size: 0.72em, fill: gray.darken(30%))[nejtmavší = nejlepší v řádku],
)

// ---- chart --------------------------------------------------------------

#let log10(x) = calc.ln(x) / calc.ln(10)

#let break-even-chart(height: 100%) = block(width: 100%, height: height, layout(sz => {
  let pad-l = 46pt
  let pad-r = 16pt
  let pad-t = 26pt
  let pad-b = 34pt
  let W = sz.width - pad-l - pad-r
  let H = sz.height - pad-t - pad-b

  let x0 = -0.6
  let x1 = 4.8
  let y0 = -0.5
  let y1 = 4.0
  let X = v => pad-l + (v - x0) / (x1 - x0) * W
  let Y = v => pad-t + (y1 - v) / (y1 - y0) * H

  let at = (x, y) => (X(log10(x)), Y(log10(y)))

  // horizontal grid + y labels [ms]
  for (v, lab) in (
    (1, "1"),
    (10, "10"),
    (100, "100"),
    (1000, "1 000"),
    (10000, "10 000"),
  ) {
    let y = Y(log10(v))
    place(top + left, line(
      start: (pad-l, y),
      end: (pad-l + W, y),
      stroke: 0.4pt + luma(205),
    ))
    place(top + left, dx: 0pt, dy: y - 5pt, box(width: pad-l - 6pt, align(right, text(
      size: 0.62em,
      fill: gray.darken(30%),
    )[#lab])))
  }

  // vertical grid + x labels [KiB]
  for (v, lab) in (
    (1, "1"),
    (10, "10"),
    (100, "100"),
    (1000, "1 000"),
    (10000, "10 000"),
  ) {
    let x = X(log10(v))
    place(top + left, line(
      start: (x, pad-t),
      end: (x, pad-t + H),
      stroke: 0.4pt + luma(205),
    ))
    place(top + left, dx: x - 22pt, dy: pad-t + H + 6pt, box(width: 44pt, align(center, text(
      size: 0.62em,
      fill: gray.darken(30%),
    )[#lab])))
  }

  // axes
  place(top + left, line(start: (pad-l, pad-t), end: (pad-l, pad-t + H), stroke: 0.8pt + black))
  place(top + left, line(start: (pad-l, pad-t + H), end: (pad-l + W, pad-t + H), stroke: 0.8pt + black))

  // break-even marker
  let bx = X(log10(1.6))
  place(top + left, line(start: (bx, pad-t), end: (bx, pad-t + H), stroke: (
    paint: gray.darken(10%),
    thickness: 1pt,
    dash: "dashed",
  )))
  place(
    top + left,
    dx: bx - 62pt,
    dy: 2pt,
    box(width: 124pt, align(center, text(size: 0.66em, weight: "bold", fill: gray.darken(35%))[bod zlomu ≈ 2 KiB])),
  )

  let ebk = bench.map(r => (r.kib, r.enc_ebk / 1000))
  let drc = bench.map(r => (r.kib, r.enc_draco / 1000))

  let series(pts, clr) = {
    for i in range(pts.len() - 1) {
      let (x_a, y_a) = pts.at(i)
      let (x_b, y_b) = pts.at(i + 1)
      let (ax, ay) = at(x_a, y_a)
      let (bx2, by2) = at(x_b, y_b)
      place(top + left, line(start: (ax, ay), end: (bx2, by2), stroke: 2.2pt + clr))
    }
    for (x, y) in pts {
      let (px, py) = at(x, y)
      place(top + left, dx: px - 2.6pt, dy: py - 2.6pt, circle(radius: 2.6pt, fill: clr, stroke: none))
    }
  }

  series(ebk, gold)
  series(drc, rgb(70, 76, 92))

  // legend (top-left inside the plot, where both curves are low)
  place(top + left, dx: pad-l + 12pt, dy: pad-t + 8pt, {
    grid(
      columns: 2,
      column-gutter: 6pt,
      row-gutter: 4pt,
      align: horizon,
      circle(radius: 3pt, fill: gold), text(size: 0.72em)[EBK (DP)],
      circle(radius: 3pt, fill: rgb(70, 76, 92)), text(size: 0.72em)[Draco 1.5.9],
    )
  })

  // axis captions
  place(top + left, dx: pad-l, dy: 2pt, text(size: 0.7em, weight: "bold")[čas komprese [ms], log])
  place(
    top + left,
    dx: pad-l + W / 2 - 70pt,
    dy: sz.height - 16pt,
    box(width: 140pt, align(center, text(size: 0.7em, fill: gray.darken(25%))[velikost vstupu [KiB], log])),
  )
}))
