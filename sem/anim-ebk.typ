// Sedm zastavení komprese pro shrnutí v pres2.typ.
//
// Stejná síť jako v anim1.typ (stejné vrcholy i trojúhelníky), ale místo
// mazání trojúhelníků je jen vybarvujeme. Stavy:
//   0  prázdná síť, prázdný stack i historie
//   1  první C
//   2  dojetí k prvnímu S (ještě bez pushe)
//   3  S je na stacku
//   4  skok: první S je konečně na řadě (další S už byl mezitím zpracován)
//   5  pop a L
//   6  hotová síť
//
// Importujeme jen data, ne animaci z anim1.typ.

#import "canvas.typ": *
#import "anim1.typ": verts, tris

#let states = anim(
  def-border(clr: black, w: 3pt),
  def-stack(pos: (300, -40), n: 3, w: 70, h: 30),
  def-hist(pos: (-400, 120)),
  ..verts,
  ..tris,
  next, // 0

  // 1 — první trojúhelník je C
  gate(16, 1),
  clers(16, 1, 17, "C"),
  add-h("C"),
  show-v(17),
  next,

  // 2 — jedeme po obvodu až k prvnímu S; stack zůstává prázdný
  clers(17, 1, 18, "C"),
  add-h("C"),
  show-v(18),
  clers(18, 1, 2, "R"),
  add-h("R"),
  clers(18, 2, 3, "R"),
  add-h("R"),
  clers(18, 3, 4, "R"),
  add-h("R"),
  gate(18, 4),
  clers(18, 4, 11, "S"),
  add-h("S"),
  next,

  // 3 — S se odkládá na stack, gate jde na levou stranu
  push(18, 11),
  gate(11, 4),
  next,

  // 4 — skok v čase: druhý S už byl pushnutý i popnutý, první S čeká
  clers(10, 11, 4, "L"),
  add-h("L"),
  clers(10, 4, 19, "C"),
  add-h("C"),
  show-v(19),
  clers(19, 4, 5, "R"),
  add-h("R"),
  clers(19, 5, 7, "S"),
  add-h("S"),
  push(19, 7),
  clers(7, 5, 6, "E"),
  add-h("E"),
  pop(),
  clers(19, 7, 8, "R"),
  add-h("R"),
  clers(19, 8, 9, "R"),
  add-h("R"),
  gate(19, 9),
  clers(19, 9, 10, "E"),
  add-h("E"),
  next,

  // 5 — konečně pop prvního S a navazující L
  pop(),
  gate(18, 11),
  clers(17, 18, 11, "L"),
  add-h("L"),
  next,

  // 6 — dojetí do konce
  gate(17, 11),
  clers(17, 11, 20, "C"),
  add-h("C"),
  show-v(20),
  clers(20, 11, 12, "R"),
  add-h("R"),
  clers(20, 12, 13, "R"),
  add-h("R"),
  clers(20, 13, 14, "R"),
  add-h("R"),
  gate(20, 14),
  clers(20, 14, 21, "C"),
  add-h("C"),
  show-v(21),
  clers(21, 14, 15, "R"),
  add-h("R"),
  clers(21, 15, 16, "R"),
  add-h("R"),
  clers(21, 16, 17, "R"),
  add-h("R"),
  gate(21, 17),
  clers(21, 17, 20, "E"),
  add-h("E"),
  no-gate,
  no-highlight,
)
