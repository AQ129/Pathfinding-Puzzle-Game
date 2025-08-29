# Assets/Script/test.py
import random
import json
import os
import argparse

def generate_level(width, height, path_width, num_enemies, enemy_speed, num_turns, label):
    # ----- Khởi tạo map -----
    grid = [[0 for _ in range(width)] for _ in range(height)]

    # ----- Chọn Start/End theo trục dài hơn -----
    if height > width:
        start = (random.randint(0, width - 1), 0)
        end   = (random.randint(0, width - 1), height - 1)
        while end[0] == start[0]:
            end = (random.randint(0, width - 1), height - 1)
        primary_axis = 'y'
    else:
        start = (0, random.randint(0, height - 1))
        end   = (width - 1, random.randint(0, height - 1))
        while end[1] == start[1]:
            end = (width - 1, random.randint(0, height - 1))
        primary_axis = 'x'

    # ----- Nở đường (theo path_width) -----
    r = max(0, path_width // 2)
    def dilate(xx, yy):
        for dy in range(-r, r + 1):
            for dx in range(-r, r + 1):
                nx, ny = xx + dx, yy + dy
                if 0 <= nx < width and 0 <= ny < height:
                    grid[ny][nx] = 1

    # ----- Lên lịch vị trí để quẹo (đảm bảo bớt thẳng) -----
    if primary_axis == 'x':
        max_turn_cols = max(0, width - 2)
        turns_need = min(num_turns, max_turn_cols)
        turn_indices = sorted(random.sample(range(1, width - 1), turns_need)) if turns_need > 0 else []
    else:
        max_turn_rows = max(0, height - 2)
        turns_need = min(num_turns, max_turn_rows)
        turn_indices = sorted(random.sample(range(1, height - 1), turns_need)) if turns_need > 0 else []

    # ----- Vẽ path chính -----
    path = []
    x, y = start
    grid[y][x] = 1
    dilate(x, y)
    path.append((x, y))

    if primary_axis == 'x':
        while x < width - 1:
            x += 1
            grid[y][x] = 1
            dilate(x, y)
            path.append((x, y))

            if x in turn_indices:
                step_y = 1 if end[1] > y else -1
                if end[1] == y:
                    step_y = random.choice([-1, 1]) if (0 < y < height - 1) else (1 if y == 0 else -1)
                y = max(0, min(height - 1, y + step_y))
                grid[y][x] = 1
                dilate(x, y)
                path.append((x, y))

        while y != end[1]:
            y += 1 if end[1] > y else -1
            grid[y][x] = 1
            dilate(x, y)
            path.append((x, y))
    else:
        while y < height - 1:
            y += 1
            grid[y][x] = 1
            dilate(x, y)
            path.append((x, y))

            if y in turn_indices:
                step_x = 1 if end[0] > x else -1
                if end[0] == x:
                    step_x = random.choice([-1, 1]) if (0 < x < width - 1) else (1 if x == 0 else -1)
                x = max(0, min(width - 1, x + step_x))
                grid[y][x] = 1
                dilate(x, y)
                path.append((x, y))

        while x != end[0]:
            x += 1 if end[0] > x else -1
            grid[y][x] = 1
            dilate(x, y)
            path.append((x, y))

    # ----- Enemy spawn -----
    patrol_positions = [(px, py) for (px, py) in path if (px, py) not in (start, end)]

    def neighbors8(cx, cy):
        for dy in (-1, 0, 1):
            for dx in (-1, 0, 1):
                if dx == 0 and dy == 0:
                    continue
                nx, ny = cx + dx, cy + dy
                if 0 <= nx < width and 0 <= ny < height:
                    yield nx, ny

    spawn_candidates_by_patrol = {}
    for (px, py) in patrol_positions:
        cands = []
        for nx, ny in neighbors8(px, py):
            if (nx, ny) != start and (nx, ny) != end and (nx, ny) != (px, py):
                cands.append((nx, ny))  # 0 hoặc 1 đều OK
        if cands:
            spawn_candidates_by_patrol[(px, py)] = cands

    desired = max(0, num_enemies)
    all_patrols = list(spawn_candidates_by_patrol.keys())
    random.shuffle(all_patrols)

    used_spawns = set()
    used_patrols = set()
    enemies = []

    for patrol in all_patrols:
        if len(enemies) >= desired:
            break
        if patrol in used_patrols:
            continue
        cands = spawn_candidates_by_patrol[patrol]
        random.shuffle(cands)
        for pos in cands:
            if pos in used_spawns:
                continue
            nx, ny = pos
            # nếu spawn trên 0, đổi thành 1 (chiếm chỗ) nhưng KHÔNG thêm vào path
            if grid[ny][nx] == 0:
                grid[ny][nx] = 1
            enemies.append({
                "pos": [nx, ny],
                "patrolPos": [patrol[0], patrol[1]],
                "speed": enemy_speed
            })
            used_spawns.add(pos)
            used_patrols.add(patrol)
            break

    # ----- Decor = mọi ô còn lại là 0, trừ Start/End -----
    decorations = []
    for yy in range(height):
        for xx in range(width):
            if grid[yy][xx] == 0 and (xx, yy) != start and (xx, yy) != end:
                decorations.append({"pos": [xx, yy]})

    # ----- JSON -----
    cells = [{"row": row} for row in grid]
    level_data = {
        "label": label,
        "width": width,
        "height": height,
        "start": list(start),
        "end": list(end),
        "cells": cells,
        "decorations": decorations,
        "enemies": enemies
    }
    return level_data


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("--index",       type=int, required=True, help="Output index: level_{index}.json")
    parser.add_argument("--width",       type=int, required=True)
    parser.add_argument("--height",      type=int, required=True)
    parser.add_argument("--path_width",  type=int, required=True)
    parser.add_argument("--num_enemies", type=int, required=True)
    parser.add_argument("--enemy_speed", type=int, required=True)
    parser.add_argument("--num_turns",   type=int, required=True)
    parser.add_argument("--out_dir",     type=str, default="Assets/StreamingAssets")
    parser.add_argument("--label",       type=str, default="Level")

    args = parser.parse_args()

    os.makedirs(args.out_dir, exist_ok=True)

    level = generate_level(
        width=args.width,
        height=args.height,
        path_width=args.path_width,
        num_enemies=args.num_enemies,
        enemy_speed=args.enemy_speed,
        num_turns=args.num_turns,
        label=args.label
    )

    out_path = os.path.join(args.out_dir, f"level_{args.index}.json")
    with open(out_path, "w") as f:
        json.dump(level, f, indent=2)

if __name__ == "__main__":
    main()
