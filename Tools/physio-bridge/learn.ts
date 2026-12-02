// Learning tools of the web version for Unity (instructions v4, part IV), as an HTML layer over the 3D area like the
// 2D schematic (view2d.ts):
//  - "Провери се": the web mini-quiz (src/physio/miniQuiz.ts) on the same running model; "tap in the 3D" questions take
//    the student's next tap on the Unity scene (learnTap), and a wrong tap asks Unity to focus the right part (learnPoll).
//  - progress marks "Научена / За преговор" (src/physio/progress.ts): the same browser storage as the web version, which
//    lives on the same origin (github.io), so a mark made on one shows on the other.
//  - a 30-second tour of the Unity simulation screen, shown once.

/* eslint-disable @typescript-eslint/no-explicit-any */
import { closeMini, miniActive, miniTap, openMini } from '../medatlas/medAtlas-3D-main/src/physio/miniQuiz';
import { currentMarks, markOf, toggleMark, type Mark } from '../medatlas/medAtlas-3D-main/src/physio/progress';

const CSS = `
#ulearn { position: fixed; z-index: 25; pointer-events: none; font-family: Inter, system-ui, -apple-system, 'Segoe UI', Roboto, sans-serif; }
#ulearn .tour { pointer-events: auto; position: absolute; left: 50%; bottom: 12px; transform: translateX(-50%); width: min(440px, calc(100% - 24px));
  max-height: calc(100% - 24px); overflow-y: auto; box-sizing: border-box; padding: 14px 16px 12px; border-radius: 16px; border: 1px solid #7cc4ff73;
  background: rgb(calc(var(--dk, 1) * 14 + (1 - var(--dk, 1)) * 239) calc(var(--dk, 1) * 22 + (1 - var(--dk, 1)) * 243) calc(var(--dk, 1) * 38 + (1 - var(--dk, 1)) * 250) / 0.922); backdrop-filter: blur(10px); -webkit-backdrop-filter: blur(10px); box-shadow: 0 12px 40px #0007; color: rgb(calc(var(--dk, 1) * 232 + (1 - var(--dk, 1)) * 15) calc(var(--dk, 1) * 240 + (1 - var(--dk, 1)) * 23) calc(var(--dk, 1) * 255 + (1 - var(--dk, 1)) * 42)); }
#ulearn .tour b { display: block; font-size: 16px; margin: 2px 0 6px; padding-right: 34px; }
#ulearn .tour p { margin: 0 0 12px; font-size: 15px; line-height: 1.45; color: rgb(calc(var(--dk, 1) * 199 + (1 - var(--dk, 1)) * 15) calc(var(--dk, 1) * 212 + (1 - var(--dk, 1)) * 23) calc(var(--dk, 1) * 234 + (1 - var(--dk, 1)) * 42)); }
#ulearn .tour-step { font-size: 12px; letter-spacing: .04em; color: rgb(calc(var(--dk, 1) * 143 + (1 - var(--dk, 1)) * 74) calc(var(--dk, 1) * 184 + (1 - var(--dk, 1)) * 96) calc(var(--dk, 1) * 255 + (1 - var(--dk, 1)) * 133)); }
#ulearn .tour-btns { display: flex; flex-wrap: wrap; justify-content: flex-end; gap: 8px; }
#ulearn .btn { min-height: 44px; padding: 0 16px; font: inherit; font-size: 15px; border-radius: 12px; border: 1px solid rgb(calc(var(--dk, 1) * 255 + (1 - var(--dk, 1)) * 15) calc(var(--dk, 1) * 255 + (1 - var(--dk, 1)) * 23) calc(var(--dk, 1) * 255 + (1 - var(--dk, 1)) * 42) / 0.149); background: rgb(calc(var(--dk, 1) * 27 + (1 - var(--dk, 1)) * 237) calc(var(--dk, 1) * 37 + (1 - var(--dk, 1)) * 241) calc(var(--dk, 1) * 56 + (1 - var(--dk, 1)) * 250)); color: rgb(calc(var(--dk, 1) * 244 + (1 - var(--dk, 1)) * 15) calc(var(--dk, 1) * 241 + (1 - var(--dk, 1)) * 23) calc(var(--dk, 1) * 232 + (1 - var(--dk, 1)) * 42)); cursor: pointer; }
#ulearn .btn.primary { background: linear-gradient(135deg, #2f7cf6, #5b5ff0); border-color: #6c9cff; font-weight: 700; }
#ulearn .mq-x { position: absolute; top: 8px; right: 8px; width: 36px; height: 36px; border: 0; border-radius: 10px; background: rgb(calc(var(--dk, 1) * 255 + (1 - var(--dk, 1)) * 15) calc(var(--dk, 1) * 255 + (1 - var(--dk, 1)) * 23) calc(var(--dk, 1) * 255 + (1 - var(--dk, 1)) * 42) / 0.059); color: inherit; cursor: pointer; font-size: 15px; }
#ulearn .mq-opts { display: grid; gap: 6px; margin: 6px 0 10px; }
#ulearn .mq-opts .btn { text-align: left; white-space: normal; }
#ulearn .mq-opts .btn.good { border-color: #34d399; background: #34d3992e; }
#ulearn .mq-opts .btn.bad { border-color: #f87171; background: #f8717129; }
#ulearn .mq-opts .btn:disabled { cursor: default; }
#ulearn .mq-stats { display: grid; grid-template-columns: repeat(auto-fill, minmax(120px, 1fr)); gap: 6px; margin: 6px 0 8px; font-size: 14px; }
#ulearn .mq-stats span { padding: 6px 8px; border-radius: 8px; background: rgb(calc(var(--dk, 1) * 255 + (1 - var(--dk, 1)) * 15) calc(var(--dk, 1) * 255 + (1 - var(--dk, 1)) * 23) calc(var(--dk, 1) * 255 + (1 - var(--dk, 1)) * 42) / 0.051); }
#ulearn .mq-stats span.abn { color: rgb(calc(var(--dk, 1) * 252 + (1 - var(--dk, 1)) * 131) calc(var(--dk, 1) * 165 + (1 - var(--dk, 1)) * 86) calc(var(--dk, 1) * 165 + (1 - var(--dk, 1)) * 86)); }
#ulearn .mq-stats small { display: block; font-size: 12px; color: rgb(calc(var(--dk, 1) * 159 + (1 - var(--dk, 1)) * 71) calc(var(--dk, 1) * 176 + (1 - var(--dk, 1)) * 85) calc(var(--dk, 1) * 200 + (1 - var(--dk, 1)) * 105)); }
#ulearn .mq-fb { margin: 4px 0 10px; font-size: 14px; line-height: 1.45; }
#ulearn .mq-fb.ok { color: rgb(calc(var(--dk, 1) * 110 + (1 - var(--dk, 1)) * 57) calc(var(--dk, 1) * 231 + (1 - var(--dk, 1)) * 120) calc(var(--dk, 1) * 183 + (1 - var(--dk, 1)) * 95)); }
#ulearn .mq-fb.no { color: rgb(calc(var(--dk, 1) * 252 + (1 - var(--dk, 1)) * 131) calc(var(--dk, 1) * 165 + (1 - var(--dk, 1)) * 86) calc(var(--dk, 1) * 165 + (1 - var(--dk, 1)) * 86)); }
:root[data-theme='light'] #ulearn { --dk: 0; }
`;

let stage: HTMLDivElement | null = null;
let focusReq = '';
let markedReq = 0;

function ensureStage(): HTMLDivElement {
  if (stage) return stage;
  const st = document.createElement('style');
  st.textContent = CSS;
  document.head.appendChild(st);
  stage = document.createElement('div');
  stage.id = 'ulearn';
  document.body.appendChild(stage);
  return stage;
}

/** Where the 3D area is, in canvas pixels with the origin at the bottom left (as view2dRect). */
export function learnRect(x: number, y: number, w: number, h: number): void {
  const b = ensureStage();
  const cv = document.querySelector('canvas') as HTMLCanvasElement | null;
  if (!cv || !cv.width || !cv.height) return;
  const r = cv.getBoundingClientRect();
  const kx = r.width / cv.width, ky = r.height / cv.height;
  b.style.left = `${(r.left + x * kx).toFixed(1)}px`;
  b.style.top = `${(r.top + (cv.height - y - h) * ky).toFixed(1)}px`;
  b.style.width = `${Math.max(0, w * kx).toFixed(1)}px`;
  b.style.height = `${Math.max(0, h * ky).toFixed(1)}px`;
}

/** Opens "Провери се" for instance s; sceneParts = the part ids of the scene on screen. */
export function learnQuiz(s: any, sceneParts: string[]): number {
  if (!s) return 0;
  closeTourU();
  openMini({
    stage: ensureStage(),
    model: s.m,
    sceneParts,
    focus: (id) => { focusReq = id; },
    marked: () => { markedReq = 1; },
  });
  return 1;
}

/** The student tapped the Unity scene on a part (or on nothing: ''); 1 if the quiz used the tap. */
export function learnTap(pid: string): number {
  return miniTap(pid || null) ? 1 : 0;
}

/** 1 while the quiz or the tour box is open (Unity then keeps sending the 3D area). */
export function learnOpen(): number {
  return miniActive() || tourBox ? 1 : 0;
}

/** What Unity has to do: "focus:<part id>", "marked", or "". */
export function learnPoll(): string {
  if (focusReq) { const r = 'focus:' + focusReq; focusReq = ''; return r; }
  if (markedReq) { markedReq = 0; return 'marked'; }
  return '';
}

export function learnClose(): void {
  closeMini();
  closeTourU();
}

// ---------- progress marks (shared with the web version) ----------
export const marksJson = (): string => JSON.stringify(currentMarks());
export const markGet = (id: string): string => markOf(id) ?? '';
export function markToggle(id: string, m: string): string {
  if (m !== 'learned' && m !== 'review') return markOf(id) ?? '';
  return toggleMark(id, m as Mark) ?? '';
}

// ---------- 30-second tour of the Unity simulation screen ----------
const TOUR_KEY = 'u-tour-done';
const TIPS: [string, string][] = [
  ['Въртене и приближаване', 'Плъзни с един пръст (или с мишката), за да завъртиш модела; с два пръста или колелцето приближаваш. „Център“ връща изгледа.'],
  ['Докосни структура', 'Докосването отваря картата ѝ: име, латинско име и функция по лекциите или по учебника, с живите числа на модела.'],
  ['Сценарии, 2D схема и „Учи“', '„Сценарии“ сменя състоянието или болестта, „2D схема“ показва същия работещ модел като схема, а в „Учи“ са „Провери се“ (3–5 въпроса) и отметките „Научена / За преговор“.'],
];
let tourBox: HTMLDivElement | null = null;
let tourStep = 0;

function closeTourU(): void {
  tourBox?.remove();
  tourBox = null;
}

function tourDone(): void {
  try { localStorage.setItem(TOUR_KEY, '1'); } catch { /* private mode */ }
  closeTourU();
}

function paintTour(): void {
  if (!tourBox) return;
  const [h, p] = TIPS[tourStep];
  const last = tourStep >= TIPS.length - 1;
  tourBox.innerHTML = `<div class="tour-step">${tourStep + 1} / ${TIPS.length}</div><b>${h}</b><p>${p}</p>
    <div class="tour-btns"><button class="btn" data-ut="skip">Пропусни</button><button class="btn primary" data-ut="next">${last ? 'Започни' : 'Напред →'}</button></div>`;
}

/** Shows the tour once (force = again, from a button). 1 if shown. */
export function learnTour(force: number): number {
  let seen = false;
  try { seen = localStorage.getItem(TOUR_KEY) === '1'; } catch { seen = true; }
  if ((seen && !force) || tourBox || miniActive()) return 0;
  tourStep = 0;
  tourBox = document.createElement('div');
  tourBox.className = 'tour';
  tourBox.setAttribute('role', 'dialog');
  tourBox.addEventListener('click', (e) => {
    const b = (e.target as HTMLElement).closest('[data-ut]') as HTMLElement | null;
    if (!b) return;
    if (b.dataset.ut === 'skip' || tourStep >= TIPS.length - 1) tourDone();
    else { tourStep++; paintTour(); }
  });
  ensureStage().appendChild(tourBox);
  paintTour();
  return 1;
}
