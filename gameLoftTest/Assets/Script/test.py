import random
import json
import sys

def generate_level(width, height, difficulty="Easy"):
    # ----- Difficulty settings -----
    settings = {
        "Easy":   {"path_width": random.randint(2, 3), "num_enemies": 2, "enemy_speed": 1, "num_turns": 3},
        "Medium": {"path_width": random.randint(1, 2), "num_enemies": 3, "enemy_speed": 2, "num_turns": 5},
        "Hard":   {"path_width": 1,                   "num_enemies": 4, "enemy_speed": 3, "num_turns": 8},
    }
    cfg = settings[difficulty]

    # ----- Khởi tạo map -----
    grid = [[0 for _ in range(width)] for _ in range(height)]

    # ----- Chọn Start/End theo trục dài hơn -----
    # Nếu height > width: đi dọc (từ trên xuống dưới); ngược lại: đi ngang (từ trái sang phải)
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
    r = cfg["path_width"] // 2
    def dilate(xx, yy):
        for dy in range(-r, r + 1):
            for dx in range(-r, r + 1):
                nx, ny = xx + dx, yy + dy
                if 0 <= nx < width and 0 <= ny < height:
                    grid[ny][nx] = 1

    # ----- Lên lịch vị trí để quẹo (đảm bảo đủ num_turns) -----
    # Chọn theo trục chính (primary)
    if primary_axis == 'x':
        max_turn_cols = max(0, width - 2)
        turns_need = min(cfg["num_turns"], max_turn_cols)
        turn_indices = sorted(random.sample(range(1, width - 1), turns_need)) if turns_need > 0 else []
    else:
        max_turn_rows = max(0, height - 2)
        turns_need = min(cfg["num_turns"], max_turn_rows)
        turn_indices = sorted(random.sample(range(1, height - 1), turns_need)) if turns_need > 0 else []

    # ----- Vẽ path chính -----
    path = []
    x, y = start
    grid[y][x] = 1
    dilate(x, y)
    path.append((x, y))

    if primary_axis == 'x':
        # Đi theo X → thỉnh thoảng rẽ theo Y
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

        # Sau khi đến cột cuối, chỉnh y để chạm End
        while y != end[1]:
            y += 1 if end[1] > y else -1
            grid[y][x] = 1
            dilate(x, y)
            path.append((x, y))
    else:
        # Đi theo Y → thỉnh thoảng rẽ theo X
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

        # Sau khi đến hàng cuối, chỉnh x để chạm End
        while x != end[0]:
            x += 1 if end[0] > x else -1
            grid[y][x] = 1
            dilate(x, y)
            path.append((x, y))

    # ----- Enemy spawn (cho phép spawn trên 0 hoặc 1; nếu là 0 thì set thành 1 nhưng KHÔNG thêm vào path) -----
    patrol_positions = [(px, py) for (px, py) in path if (px, py) not in (start, end)]

    def neighbors8(cx, cy):
        for dy in (-1, 0, 1):
            for dx in (-1, 0, 1):
                if dx == 0 and dy == 0:
                    continue
                nx, ny = cx + dx, cy + dy
                if 0 <= nx < width and 0 <= ny < height:
                    yield nx, ny

    # Liệt kê spawn candidate cho từng patrol:
    # - Không phải Start/End
    # - Khác chính patrol (pos != patrolPos)
    # - Có thể là grid==0 hoặc grid==1
    spawn_candidates_by_patrol = {}
    for (px, py) in patrol_positions:
        cands = []
        for nx, ny in neighbors8(px, py):
            if (nx, ny) != start and (nx, ny) != end and (nx, ny) != (px, py):
                cands.append((nx, ny))
        if cands:
            spawn_candidates_by_patrol[(px, py)] = cands

    desired = cfg["num_enemies"]
    all_patrols = list(spawn_candidates_by_patrol.keys())
    random.shuffle(all_patrols)

    used_spawns = set()   # để không trùng pos giữa các enemy
    used_patrols = set()  # để không trùng patrolPos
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
            # Nếu spawn trên ô 0, chuyển ô đó thành 1 để đánh dấu chiếm chỗ (KHÔNG thêm vào path)
            if grid[ny][nx] == 0:
                grid[ny][nx] = 1

            enemies.append({
                "pos": [nx, ny],                      # có thể là 1 (nếu hồi nãy là 0 thì vừa set thành 1)
                "patrolPos": [patrol[0], patrol[1]],  # path canh (1)
                "speed": cfg["enemy_speed"]
            })
            used_spawns.add(pos)
            used_patrols.add(patrol)
            break
    # Nếu không đủ chỗ, số enemy sinh ra có thể < desired (an toàn, không kẹt)

    # ----- Decor = mọi ô 0, trừ Start/End (enemy spawn trên 0 đã bị set thành 1 nên không còn là decor) -----
    decorations = []
    for yy in range(height):
        for xx in range(width):
            if grid[yy][xx] == 0 and (xx, yy) != start and (xx, yy) != end:
                decorations.append({"pos": [xx, yy]})

    # ----- Xuất JSON -----
    cells = [{"row": row} for row in grid]
    level_data = {
        "difficulty": difficulty,
        "width": width,
        "height": height,
        "start": list(start),
        "end": list(end),
        "cells": cells,
        "decorations": decorations,
        "enemies": enemies
    }
    return level_data

# ----- CLI -----
if __name__ == "__main__":
    w, h, diff = int(sys.argv[1]), int(sys.argv[2]), sys.argv[3]
    level = generate_level(w, h, diff)
    with open("Assets/StreamingAssets/level.json", "w") as f:
        json.dump(level, f, indent=2)
