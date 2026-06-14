# AI Usage Disclosure

## Tools used

- **Claude (Sonnet)** — folosit agentic pornind de la scheletul `dotNETUVT/ProjectSkeleton`
  si ca rubber-duck pentru design si debugging.
- **Claude (Opus)** — folosit la inceput pentru brainstorming-ul ideii si al structurii.

Nu am folosit alte unelte AI (GitHub Copilot, ChatGPT, Cursor, Gemini etc.).

## Cum a fost folosit AI-ul

| Activitate | Cum a fost implicat AI-ul |
| --- | --- |
| Brainstorming design | Chat — variante de joc si layout-ul solutiei. Deciziile finale sunt ale mele. |
| Logica de joc (Core) | Scrisa de mine: `Grid`, `LineView`, `MoveEngine`, `Game`, starile de win/lose. |
| Salvarea scorului | Scrisa de mine: `Hosting/ScorStore.cs` (citire/scriere intr-un fisier text). |
| Loop principal | Scris de mine: `Hosting/GameHost.cs` (input, update, randare). |
| Stratul de randare SDL | Scris in mare parte cu ajutorul AI (plumbing peste Silk.NET), apoi inteles si ajustat de mine. |
| Documentatie | Draft cu AI, apoi editata de mine. |
| Assets | Nu exista assets externe (fontul bitmap e cod pur). |

## Regiuni generate de AI

Zona care e output verbatim AI e marcata inline cu `// AI-generated` / `// end AI-generated`:

- `Rendering/BitmapFont.cs` — tabela de glyphs 5x7 (cifre, litere, punctuatie). Date mecanice
  de bitmap; scrierea lor de mana nu are valoare didactica.

Pe langa acest bloc, stratul de randare SDL (`Rendering/SdlRenderer.cs`, `Palette.cs`,
`Color.cs`) si scaffolding-ul de input (`Hosting/Command.cs`, `Hosting/InputMapper.cs`)
au fost generate in mare parte de AI si apoi revizuite de mine.

## Estimare

Aproximativ **40%** din liniile de cod C# sunt generate sau puternic asistate de AI
(in special stratul de randare si fontul bitmap). Restul de ~60% — logica de joc,
loop-ul principal si salvarea scorului — sunt scrise de mine. Pot explica si modifica
orice linie din repo.
