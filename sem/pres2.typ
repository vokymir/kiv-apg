#import "@preview/touying:0.8.0": *
#import themes.university: *

#import "@preview/numbly:0.1.0": numbly

#import "./canvas.typ": *
#import "./bench.typ": *

#show: university-theme.with(
  aspect-ratio: "16-9",
  config-info(
    title: [Edgebreaker],
    subtitle: [Komprese konektivity trojúhelníkových sítí],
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
  Obrázek #fig-index(it.location())#it.separator #it.body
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
      #text(size: 3.4em, weight: "black", fill: rgb(201, 151, 0))[Edgebreaker]
      #v(0pt)
      #text(size: 0.9em)[Komprese konektivity trojúhelníkových sítí.]
      #v(24pt)
      #text(size: 0.8em, fill: gray.darken(25%))[Jakub Vokoun - KIV/APG - 17. 12. 2026]
    ]
  ]
]

// ===================================================================== shrnutí

= Připomenutí

== Komprese

#import "anim-ebk.typ"

#slide(repeat: 7, self => {
  let i = self.subslide - 1
  [
    #figure(
      draw(anim-ebk.states.at(i), size: (80%, 80%)),
      caption: [Průběh komprese na vzorové trojúhelníkové síti.],
    )
  ]
})

== Dekomprese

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
      *Wrap & Zip* \
      #text(size: 0.85em, fill: gray.darken(20%))[Rossignac & Szymczak, 1999]

      Zjednodušeně demonstrováno minule.

      Stejný průchod jako kodér, navíc _občas_ slepí dvě hrany.
    ]
  ],
  [
    #block(
      width: 100%,
      fill: luma(247),
      radius: 4pt,
      inset: 11pt,
    )[
      *Spirale Reversi* \
      #text(size: 0.85em, fill: gray.darken(20%))[Isenburg & Snoeyink, 2001]

      Ne tak intuitivní, ale efektivnější.

      Prochází CLERS pozpátku, takže některé informace má _zdarma_.
    ]
  ],
)

== Co nám Rossignac zamlčel

Základní algoritmus předpokládá kouli nebo kruh (doslova _meshes homeomorphic to
a circle/sphere_). Reálné sítě ale mají díry, handly a víc komponent.

#v(0.6em)

#align(center)[
#table(
  columns: (auto, auto, auto),
  inset: (x: 9pt, y: 6pt),
  align: (left, left, left),
  stroke: none,
  table.header(
    [#text(weight: "bold")[Situace]],
    [#text(weight: "bold")[Symbol]],
    [#text(weight: "bold")[Třeba uložit navíc]],
  ),
  table.hline(stroke: 0.7pt + black),
  [komponenta], [...], [délku hranice],
v(0.6em), v(0.6em), v(0.6em),
  [díra], [#eb-sym("s")], [délka díry + co slepit],
v(0.6em), v(0.6em), v(0.6em),
  [handle], [#eb-sym("s")], [co slepit],
  table.hline(stroke: 0.7pt + black),
)]

== Literatura

#set text(size: 21.5pt)

- J. Rossignac: *Edgebreaker* (1999) @rossignac1999edgebreaker
- Rossignac et al.: *Edgebreaker on a Corner Table* (2003) @rossignac2003corner 
- Lewiner et al.: *Efficient Edgebreaker for Arbitrary Topology* (2004) @lewiner2004efficient 
- Rossignac & Szymczak: *Wrap & Zip* (1999) @rossignac1999wrapzip
- Isenburg & Snoeyink: *Spirale Reversi* (2001) @isenburg2001spirale 
- J. Rossignac: *Edgebreaker presentation* (1999) @eb-slides
- Z. Leskovec et al: *Edgebreaker Compression for Arbitrary Meshes* (2025) @leskovec_edgebreaker

// ================================================================ jak na to

= Implementace

== Binární soubor `.ebk`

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
  [CLERS], [prefixové kódování],
  [topologie], [_které hrany spojit_],
  [komponenty], [délky hranic komponent (i 0)],
  [vrcholy], [geometrie],
  table.hline(stroke: 0.7pt + black),
)
  

== Geometrie

- Kvantizace na *16 bitů*
- Dva kodeky: `RAW` a `DELTA_PARALLELOGRAM`.
- *Žádné* aritmetické ani entropické kódování.

== Poslední informace

- jazyk #box(baseline: 30%, image("images/odinlang_logo.png", height: 32pt))
  a grafická knihovna #box(baseline: 30%, image("images/raylib_logo.png", height: 38pt))

- knihovna a `cmd` nástroj pro (de)kompresi validních `.obj` souborů


- vizualizátor pro snazší pochopení algoritmu budoucími generacemi


// ==================================================================== výsledky

= Výsledky


== Metodika

- data: *46 248* obj, některé nejprve převedeny z jiných formátů
- *25 049* z nich validní
- datasety: #link("https://github.com/Thingi10K/Thingi10K")[Thingi10K] (8 859), 
  TestData (poskytl L. Váša) (37 224),
  #link("http://graphics.stanford.edu/pub/3Dscanrep/")[Stanford (pub)],
  #link("http://graphics.stanford.edu/data/3Dscanrep/")[Stanford (data)],
  #link("https://www.cs.cmu.edu/~kmcrane/Projects/ModelRepository/")[Crane],
  #link("https://github.com/alecjacobson/common-3d-test-models")[Jacobson],
  #link("https://sites.cc.gatech.edu/projects/large_models/")[Georgia Tech],
  syntetické
- většina dat ze snímání skutečných objektů -> nejčastější odmítnutí
  ne-manifoldní vrcholy (>20 000)

- každá validní mesh byla zkomprimována a dekomprimována jak mojí implementací, 
  tak pomocí #link("https://google.github.io/draco/")[Draco (google)].

== Stroj a referenční nastavení

- Intel i5-1035G1 (4C/8T), 8 GB RAM, CachyOS Linux.
- EBK: 16bitová kvantizace, build s `-o:speed`, samostatný proces
- Draco 1.5.9: `-cl 10 -qp 16`, build v `Release` módu, samostatný proces.

== Velikost

Podíl zkomprimovaného souboru na vstupním OBJ. *Menší je lepší.* \
#text(size: 0.85em, fill: gray.darken(20%))[
  n = počet souborů v bucketu (společná množina EBK ∩ Draco).
]

#v(0.7em)

#alternatives(
  position: horizon + center,
  [
    #align(center)[
      #size-table()
      #v(0.7em)
      #text(size: 0.8em, fill: gray.darken(20%))[
        Hodnoty jsou podíl `.ebk` / `.obj` (resp. `.drc` / `.obj`) v procentech.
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

== Čas

Medián času na soubor. *Menší je lepší.* Dekomprese EBK je Spirale Reversi. \
#text(size: 0.85em, fill: gray.darken(20%))[
  Draco včetně spuštění procesu; EBK měřený v procesu.
]

#v(0.7em)

#alternatives(
  position: horizon + center,
  [
    #align(center)[
    #time-table()
    #v(0.7em)
    #text(size: 0.8em, fill: gray.darken(20%))[
      Komprese i dekomprese zvlášť; EBK a Draco vždy v páru.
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

== Bod zlomu

#break-even-chart(height: 380pt)

// ===================================================================== ukázka

#focus-slide[
  #align(center)[
    #text(size: 2.6em, weight: "black")[Ukázka]
  ]
]

#bibliography("refs.bib", title: [Zdroje])
