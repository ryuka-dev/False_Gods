# Changelog

## 0.4.4

- **Fixed: the boss's explosive barrels did not explode on SULFUR 1.1.1.** The game changed how an explosion is started, and 0.4.3 was built before that. This version is built for 1.1.1, so the barrels go off again and do the same damage as before.
- Fixed: in Traditional Chinese, part of the boss's title was shown in Simplified Chinese.
- Played from the cave portal to the boss's death on SULFUR 1.1.1, in co-op with SULFUR Together 1.14.0.

## 0.4.3

- **Fixed: the boss's explosive barrels did not explode.** Since SULFUR 0.19.9 the game starts an explosion a
  little differently, and 0.4.2 had been built before that change, so its barrels failed at the moment they were
  meant to go off. This release is rebuilt for SULFUR 1.0.2 and the barrels explode again, with the same blast and
  damage as before.
- Nothing else changed. Built and checked on SULFUR 1.0.2, in single-player and in SULFUR Together co-op.

## 0.4.2

- **Updated for SULFUR 0.19 (Dungeons & Magic).** The game reworked how a room carries the points it spawns
  things at, and the mod builds its arena as a room, so it had to follow. Nothing about the fight, the arena,
  the way in and out, the loot or the co-op behaviour changed.
- Verified in game on 0.19.3: the arena builds, its navigation links connect, the boss fight runs to the end,
  and ordinary cave levels generate and populate exactly as they did before.

## 0.4.1

- **Fixed a large frame-rate loss.** The mod was searching the entire level for two things it needed, on every
  single frame, in every level of the game — instead of only where and when it had to look. It cost roughly
  half the frame rate on the machine it was measured on (110 down to about 50), everywhere, whether or not you
  had ever been near the arena. Both searches now happen only when there is something to find.
- Nothing else changed: the boss, the arena, the way in and out, the loot and the co-op behaviour are all
  exactly as they were in 0.4.0.

## 0.4.0

First release.

- A new boss with its own hand-sculpted cave arena, and a way in and out of it.
- **Getting there:** kill the Cousin, the goblin caves' own boss, and a lit portal opens in the room where it
  fell. Walk in and the whole party goes through.
- **Getting out:** the way out is behind rock until the fight is over. Then jump the pit.
- The reward is worth about three times what the Cousin pays.
- **Co-op:** works in SULFUR Together, host-authoritative. The adapter that connects the two ships in this
  package and turns itself on only when SULFUR Together is installed.
- The boss is announced by its own name, translated into all fourteen languages the game ships, and it follows
  the language you switch to.
