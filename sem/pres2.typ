#import "@preview/touying:0.8.0": *
#import themes.university: *

#import "@preview/numbly:0.1.0": numbly

#import "./canvas.typ": *
#import "./bench.typ": *

#show: university-theme.with(
  aspect-ratio: "16-9",
  config-info(
    title: [Edgebreaker],
    subtitle: [komprese konektivity trojúhelníkových sítí],
    author: [Jakub Vokoun],
    date: "17.12.2026",
    institution: [Fakulta aplikovaných věd ZČU],
    contact: [#link("mailto:javok@students.zcu.cz")],
  ),
  config-colors(
    primary: rgb(201, 151, 0),
    secondary: rgb(187, 189, 199),
    tertiary: rgb("#000"),
    neutral-lightest: rgb("#ffffff"),
    neutral-darkest: rgb("#000000"),
  ),
)

#set heading(numbering: numbly("{1}.", default: "1.1"))

#set figure(numbering: none)

#let fig-key(f) = repr(f.caption.body)
#let fig-index(loc) = {
  let seen = ()
  for f in query(selector(figure).before(loc)) {
    if f.caption != none and fig-key(f) not in seen { seen.push(fig-key(f)) }
  }
  seen.len()
}

#show figure.caption: it => context [
  obrázek #fig-index(it.location())#it.separator #it.body
]

// ---------------------------------------------------------------- titulní strana

// Fotku (pun: Rossignac a zlomená hrana) sem doplním později.
#slide(
  config: utils.merge-dicts(
    config-page(header: none, footer: none, margin: (x: 2.5em, y: 2em)),
    config-common(freeze-slide-counter: true),
  ),
)[
  #align(center + horizon)[
    #block(breakable: false, width: 100%)[
      #text(size: 3.4em, weight: "black", fill: rgb(201, 151, 0))[edgebreaker]
      #v(0pt)
      #text(size: 0.9em)[komprese konektivity trojúhelníkových sítí]
      #v(24pt)
      #text(size: 0.8em, fill: gray.darken(25%))[Jakub Vokoun - KIV/APG - 17. 12. 2026]
    ]
  ]
]

// ===================================================================== shrnutí

= připomenutí

== komprese

#import "anim-ebk.typ"

#slide(repeat: 7, self => {
  let i = self.subslide - 1
  [
    #figure(
      draw(anim-ebk.states.at(i), size: (80%, 80%)),
      caption: [průběh komprese na trojúhelníkové síti],
    )
  ]
})

== dekomprese

#grid(
  columns: (1fr, 1fr),
  column-gutter: 1em,
  [
    #block(
      width: 100%,
      fill: luma(247),
      radius: 4pt,
      inset: 11pt,
    )[
      *wrap & zip* \
      #text(size: 0.85em, fill: gray.darken(20%))[Rossignac & Szymczak, 1999]

      - zjednodušeně demonstrováno minule

      - stejný průchod jako kodér, navíc _občas_ slepí dvě hrany
    ]
  ],
  [
    #block(
      width: 100%,
      fill: luma(247),
      radius: 4pt,
      inset: 11pt,
    )[
      *spirale reversi* \
      #text(size: 0.85em, fill: gray.darken(20%))[Isenburg & Snoeyink, 2001]

      - ne tak intuitivní, ale efektivnější

      - prochází CLERS pozpátku, některé informace má _zdarma_
    ]
  ],
)

== co nám Rossignac zamlčel

- základní algoritmus předpokládá kouli nebo kruh (doslova _meshes homeomorphic to
a circle/sphere_)
- reálné sítě ale mají díry, handly a víc komponent

#v(0.6em)

#align(center)[
#table(
  columns: (auto, auto, auto),
  inset: (x: 9pt, y: 6pt),
  align: (left, left, left),
  stroke: none,
  table.header(
    [#text(weight: "bold")[situace]],
    [#text(weight: "bold")[symbol]],
    [#text(weight: "bold")[třeba uložit navíc]],
  ),
  table.hline(stroke: 0.7pt + black),
  [komponenta], [...], [délku hranice],
v(0.6em), v(0.6em), v(0.6em),
  [díra], [#eb-sym("s")], [délka díry + co slepit],
v(0.6em), v(0.6em), v(0.6em),
  [handle], [#eb-sym("s")], [co slepit],
  table.hline(stroke: 0.7pt + black),
)]

== literatura

#set text(size: 21.5pt)

- J. Rossignac: *Edgebreaker* (1999) @rossignac1999edgebreaker
- Rossignac et al.: *Edgebreaker on a Corner Table* (2003) @rossignac2003corner 
- Lewiner et al.: *Efficient Edgebreaker for Arbitrary Topology* (2004) @lewiner2004efficient 
- Rossignac & Szymczak: *Wrap & Zip* (1999) @rossignac1999wrapzip
- Isenburg & Snoeyink: *Spirale Reversi* (2001) @isenburg2001spirale 
- J. Rossignac: *Edgebreaker presentation* (1999) @eb-slides
- Z. Leskovec et al: *Edgebreaker Compression for Arbitrary Meshes* (2025) @leskovec_edgebreaker

// ================================================================ jak na to

= implementace

== binární soubor `.ebk`

#table(
  columns: (1fr, 3fr),
  inset: (x: 6pt, y: 10pt),
  align: (left, left),
  stroke: none,
  table.header(
    [#text(weight: "bold")[část]],
    [#text(weight: "bold")[obsah]],
  ),
  table.hline(stroke: 0.7pt + black),
  [hlavička], [magic `EDGB`, verze, kvantizace + kodek (komprese geometrie)],
  [CLERS], [aritmetické kódování],
  [topologie], [_které hrany spojit_],
  [komponenty], [délky hranic komponent (i 0)],
  [vrcholy], [geometrie],
  table.hline(stroke: 0.7pt + black),
)
  

== geometrie

- kvantizace na *16 bitů*
- dva kodeky: `RAW` a `DELTA_PARALLELOGRAM`

== poslední informace

- jazyk implementace #box(baseline: 30%, image("images/odinlang_logo.png", height: 32pt))
  a grafická knihovna #box(baseline: 30%, image("images/raylib_logo.png", height: 38pt))

- knihovna a `cmd` nástroj pro (de)kompresi validních `.obj` souborů


- vizualizátor pro snazší pochopení algoritmu budoucími generacemi


// ==================================================================== výsledky

= výsledky

== metodika

- data: *46 248* OBJ, některé nejprve převedeny z jiných formátů
- *25 063* validních (*54,2 %*), *25 049* společných s Dracem
- datasety: #link("https://github.com/Thingi10K/Thingi10K")[Thingi10K] (8 859), 
  TestData [poskytl L. Váša] (37 224),
  #link("http://graphics.stanford.edu/pub/3Dscanrep/")[Stanford (pub)],
  #link("http://graphics.stanford.edu/data/3Dscanrep/")[Stanford (data)],
  #link("https://www.cs.cmu.edu/~kmcrane/Projects/ModelRepository/")[Crane],
  #link("https://github.com/alecjacobson/common-3d-test-models")[Jacobson],
  #link("https://sites.cc.gatech.edu/projects/large_models/")[Georgia Tech],
  syntetické
- většina dat ze snímání skutečných objektů -> nejčastější odmítnutí
  ne-manifoldní vrcholy (19 168)

- každá validní mesh byla zkomprimována a dekomprimována jak mojí implementací, 
  tak pomocí #link("https://google.github.io/draco/")[Draco (Google)].

== stroj a referenční nastavení

- _consumer-grade HW_ (už starší)
- Intel i5-1035G1 (4C/8T), 8 GB RAM, CachyOS Linux.
- EBK: build s `-o:speed`, 16bitová kvantizace, externí proces.
- Draco 1.5.9: `-cl 10 -qp 16`, build v `Release` módu, externí proces.
- oba měřené stejně jako CLI procesy (včetně startu a I/O), takže podmínky jsou
  srovnatelné

== velikost

- podíl zkomprimovaného souboru na vstupním obj (*menší je lepší*) \
#text(size: 0.85em, fill: gray.darken(20%))[
  n = počet souborů v bucketu (společná množina EBK $inter$ Draco).
]

#v(0.7em)

#alternatives(
  position: horizon + center,
  [
    #align(center)[
      #size-table()
      #v(0.7em)
      #text(size: 0.8em, fill: gray.darken(20%))[
        hodnoty jsou podíl `.ebk` / `.obj` (resp. `.drc` / `.obj`) v procentech
      ]
    ]
  ],
  [
    #align(center)[
      #size-table(color: true)
      #v(0.7em)
      #heat-legend()
    ]
  ],
)

== čas

- medián času na soubor (*menší je lepší*)  \
#text(size: 0.85em, fill: gray.darken(20%))[
  dekomprese EBK je Spirale Reversi
]

#v(0.7em)

#alternatives(
  position: horizon + center,
  [
    #align(center)[
    #time-table()
    #v(0.7em)
    #text(size: 0.8em, fill: gray.darken(20%))[
      komprese i dekomprese zvlášť; EBK a Draco vždy v páru
    ]
  ]
  ],
  [
    #align(center)[
    #time-table(color: true)
    #v(0.7em)
    #heat-legend()
  ]
  ],
)

// == Bod zlomu
//
// #break-even-chart(height: 380pt)

// ===================================================================== ukázka

#focus-slide[
  #align(center)[
    #text(size: 2.6em, weight: "black")[ukázka]
  ]
]

#bibliography("refs.bib", title: [zdroje])
