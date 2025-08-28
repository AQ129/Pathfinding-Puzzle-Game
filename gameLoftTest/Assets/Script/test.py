import random
import json
import sys

def generate_level(width, height, difficulty="Easy"):
    # ----- Difficulty settings -----
    settings = {
        "Easy": {
            "path_width": random.randint(2, 3),
            "num_enemies": 3,
            "enemy_speed": 1,
            "num_turns": 3,
            "num_decor": 5
        },
        "Medium": {
            "path_width": random.randint(1, 2),
            "num_enemies": 5,
            "enemy_speed": 2,
            "num_turns": 5,
            "num_decor": 8
        },
        "Hard": {
            "path_width": 1,
            "num_enemies": 8,
            "enemy_speed": 3,
            "num_turns": 8,
            "num_decor": 12
        }
    }
    cfg = settings[difficulty]

    # ----- Khởi tạo map -----
    grid = [[0 for _ in range(width)] for _ in range(height)]

    # ----- Chọn Start (S) và End (E) ở mép bản đồ -----
    start = (0, random.randint(0, height - 1))
    end = (width - 1, random.randint(0, height - 1))
    while(end[1] == start[1]):
        end = (width - 1, random.randint(0, height - 1))
    # ----- Tạo path chính -----
    path = [start]
    x, y = start
    turns = 0
    while x < width - 1:
        # Tiến về phía End
        if turns < cfg["num_turns"] and random.random() < 0.3:
            # thêm ngẫu nhiên lên/xuống
            step_y = 1 if end[1] > y else -1
            y = max(0, min(height - 1, y + step_y))
            turns += 1
        else:
            x += 1
        path.append((x, y))

        # Vẽ path rộng ra theo cfg["path_width"]
        if x > 0 and grid[y][x-1] == 1 or (x < width-1 and grid[y][x+1] == 1):
            # đang đi ngang → mở rộng theo chiều dọc
          for dy in range(-(cfg["path_width"]//2), cfg["path_width"]//2 + 1):
            yy = y + dy
            if 0 <= yy < height:
                grid[yy][x] = 1
            else:
                # đang đi dọc → mở rộng theo chiều ngang
                for dx in range(-(cfg["path_width"]//2), cfg["path_width"]//2 + 1):
                    xx = x + dx
                    if 0 <= xx < width:
                        grid[y][xx] = 1


    # ----- Decorations (chỉ random vị trí trên ô trống) -----
    decorations = []
    for _ in range(cfg["num_decor"]):
        while True:
            dx, dy = random.randint(0, width-1), random.randint(0, height-1)
            if grid[dy][dx] == 0 and (dx,dy) != start and (dx,dy) != end:  # chỉ đặt ở wall
                decorations.append({
                    "pos": (dx, dy)
                })
                break

    # ----- Enemies (spawn cạnh path, không trên path) -----
    enemies = []
    enemy_positions = set()
    patroPost = set()
    for _ in range(cfg["num_enemies"]):
        # chọn ngẫu nhiên 1 ô thuộc path
        px, py = random.choice(path)
        while((px,py) == start or (px,py) == end):
            px, py = random.choice(path)
        # thử spawn enemy bên cạnh path
        found = False
        for _ in range(20):  # thử tối đa 20 lần
            nx, ny = px + random.choice([0, -1, 1]), py + random.choice([0, -1, 1])
            while(nx == px and ny == py):
                nx, ny = px + random.choice([0, -1, 1]), py + random.choice([0, -1, 1])
            if 0 <= nx < width and 0 <= ny < height and grid[ny][nx] == 0 and (nx,ny) != start \
                and (nx,ny) != end and (nx,ny) not in enemy_positions and (px,py) not in patroPost and (px,py) not in enemy_positions:
                enemies.append({
                    "pos": (nx, ny),
                    "patrolPos": (px, py),
                    "speed": cfg["enemy_speed"]
                })
                enemy_positions.add((nx,ny))
                patroPost.add((px,py))
                found = True
                break
        if not found:
            pass  # nếu không tìm được thì bỏ qua enemy này
    cells = []
    for i in range(height):
        cells.append({
            "row": grid[i]
        })
    
    # ----- Xuất JSON -----
    level_data = {
        "difficulty": difficulty,
        "width": width,
        "height": height,
        "start": start,
        "end": end,
        "cells": cells,
        "decorations": decorations,
        "enemies": enemies
    }

    return level_data


# ----- Test -----
if __name__ == "__main__":
    w, h, diff = int(sys.argv[1]), int(sys.argv[2]), sys.argv[3]
    level = generate_level(w, h, diff)

    with open("Assets/StreamingAssets/level.json", "w") as f:
        json.dump(level, f, indent=2)

    # print("Level exported to Assets/Resources/level.json")
