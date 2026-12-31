# HOW IT WORKS

JumpOrDie mein player 6x6 tiles ke grid par chhoti jumps karta hai. Har landing par score badhta hai aur jis tile par player land karta hai uska timer shuru hota hai. Player ko tile girne se pehle agla jump karna hota hai.

## Game ka flow

1. `GameManager` difficulty aur game screens ko control karta hai.
2. `GridManager` tiles banata hai aur player ko beech ke tile par rakhta hai.
3. `PlayerInput` keyboard, swipe ya mouse drag se direction leta hai aur `PlayerController` ko bhejta hai.
4. `PlayerController` jump karta hai. Landing ke baad `GridManager` score badhata hai aur `Tile` ka crack timer shuru karta hai.
5. Repair tile par land karne se poora grid reset hota hai. Player ke neeche wale tile ka timer phir shuru hota hai.
6. `UIManager` score, best score aur screens dikhata hai. `AudioManager` optional sounds chalata hai. `CameraFit` poore grid ko camera mein fit karta hai.

## Har script kya karti hai

- `GameManager.cs`: game ka main controller hai. Difficulty chunna, naya game, restart, menu aur game over yahin se chalte hain. Ye score, grid, UI aur audio scripts ko jodta hai.
- `ScoreManager.cs`: current score rakhta hai aur har difficulty ka best score alag `PlayerPrefs` key mein save karta hai.
- `GridManager.cs`: grid banata/reset karta hai, player ki tile track karta hai aur repair tile place karta hai.
- `Tile.cs`: landing ke baad tile ko shake aur color change karwata hai, phir girata hai. Repair tile ka mark bhi banata hai.
- `PlayerController.cs`: ek tile ki chaar directions mein jump, ek buffered move, aur off-grid ya hole par game over sambhalta hai.
- `PlayerInput.cs`: keyboard ke WASD/arrow keys, mobile swipe aur mouse drag padhta hai. UI button par shuru hui swipe ko ignore karta hai.
- `UIManager.cs`: start menu, difficulty buttons, score HUD, mute button aur game-over screen runtime par banata hai. Phone safe area bhi apply karta hai.
- `AudioManager.cs`: music aur sound-effect clips ke Inspector slots rakhta hai. Clip khali ho to sound call chup-chaap skip hoti hai.
- `CameraFit.cs`: grid ke bounds ke hisaab se orthographic camera fit karta hai aur screen size badalne par phir fit karta hai.

## Badalne layak values

Ye values Unity Inspector mein component ke andar milti hain:

- `GameManager > Difficulties`: har difficulty ka naam, starting break delay, minimum break delay, har point par delay ki kami, aur repair tile ka jump interval.
  - Low: `1.0`, `0.55`, `0.008`, `6`
  - Medium: `0.8`, `0.40`, `0.010`, `8`
  - High: `0.6`, `0.28`, `0.012`, `11`
- `GridManager`: `tilePrefab`, `gridSize` (default `6`) aur `spacing` (default `1`).
- `PlayerController`: `jumpHeight` (`0.75`), `jumpDuration` (`0.22`) aur `visualAnimator`.
- `PlayerInput`: `player` reference aur `swipeThreshold` (`45` pixels).
- `Tile`: `crackColor`, `shakeAmount` (`0.025`) aur `fallDuration` (`0.45` seconds).
- `CameraFit`: `targetCamera`, `grid` aur `padding` (`0.65`).
- `AudioManager`: `music`, `jump`, `land`, `crack`, `fall`, `repair`, `gameOver`, `newBest` aur `button` clips. Audio files khud add kar sakte ho.

`UIManager` ka layout code se banta hai, Inspector fields se nahi. Colors, text sizes, button placement aur reference resolution (`1080 x 1920`) ko `UIManager.cs` mein badlo. `PlayerInput.cs` mein keyboard key mapping bhi code mein hai.

Best score keys `JumpOrDie_Best_Low`, `JumpOrDie_Best_Medium`, `JumpOrDie_Best_High` hain. Mute preference `JumpOrDie_Muted` mein save hoti hai. `ScoreManager.cs` ya `UIManager.cs` mein key badalne par purana saved data apne aap migrate nahi hoga.
