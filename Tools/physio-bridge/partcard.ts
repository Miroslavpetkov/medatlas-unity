// The part card of the web physiology screen (src/physio/partCard.ts) for Unity: the same two sources ("Лекции |
// Учебник"), the same texts, "Още" sections, source badge and live numbers. Unity draws the card from this JSON.

/* eslint-disable @typescript-eslint/no-explicit-any */
import { LECTURES_PUBLIC } from '../medatlas/medAtlas-3D-main/src/physio/lectures';

const bg = (t: any): string => (t && typeof t === 'object' && 'bg' in t ? t.bg : t ?? '');

/** Card content for part pid of instance s, from source 'lec' or 'book' (as content() and openCard() on the web). */
export function partCard(s: any, pid: string, src: string): string {
  if (!s) return '';
  const m = s.m;
  const p = (m.parts ?? []).find((x: any) => x.id === pid);
  if (!LECTURES_PUBLIC) src = 'book';
  let text: string | null = null, badge = '';
  const more: { h: string; t: string }[] = [];
  if (src === 'lec') {
    const n = m.lectureNotes?.[pid];
    if (n) {
      text = bg(n.text);
      for (const x of n.more ?? []) more.push({ h: bg(x.h), t: bg(x.t) });
      badge = bg(n.src);
    }
  } else if (p && m.textbookParts !== false) {
    text = bg(p.description);
    if (p.fn) more.push({ h: 'Функция', t: bg(p.fn) });
    if (p.clinical) more.push({ h: 'Клинично значение', t: bg(p.clinical) });
    if (p.facts?.length) more.push({ h: 'Ключови факти', t: p.facts.map(bg).join(' ') });
    badge = 'Текст на атласа · за сверка с Витанова';
  }
  let none = '';
  if (!text) {
    none = src === 'lec'
      ? (m.lectureNotes && Object.keys(m.lectureNotes).length ? 'В лекциите няма текст за тази част.' : 'По тази тема няма лекция от МУ Плевен — моделът има само текст по учебника.')
      : m.textbookParts === false ? 'Текстът по учебника за този модел още не е добавен.' : 'Все още няма текст за тази част.';
  }
  // live numbers on the card (partStats), formatted as the web card does
  const ids: string[] = m.partStats?.[pid] ?? [];
  const st = ids.length ? s.inst.stats() : {};
  const live = (m.stats ?? []).filter((x: any) => ids.includes(x.id)).map((x: any) => {
    const v = st[x.id];
    return { label: bg(x.label), unit: bg(x.unit) ?? '', value: v === undefined ? '–' : typeof v === 'string' ? v : Number.isFinite(v) ? Number(v).toFixed(x.dp ?? 0) : '–' };
  });
  return JSON.stringify({
    found: !!p, name: p ? bg(p.name) : '', latin: p?.latin ?? '', src, lectures: LECTURES_PUBLIC,
    text: text ?? '', none, toBook: src === 'lec' && m.textbookParts !== false, more, badge, live,
  });
}
