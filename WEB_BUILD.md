# Playing Reminisce in a browser

## 1. Get it opening again

1. Run `git lfs pull` (or the models are empty placeholders), then open `src/` with Unity **2021.3.24f1**.
2. Three scripts were never committed. Stand-ins are in `Assets/0_Scripts/Reconstructed/`, written from how the other
   scripts and scenes use them. If you find the originals (look in `Assets/OtherAssets/`, which `.gitignore` excludes),
   delete that folder and commit the originals.
3. Press Play in `MainMenu`. Check: the menu button opens the house, casting the mirror and walking through it switches
   between present and past, and the level exits work.

## 2. Build

File > Build Settings > WebGL > Switch Platform > Build (add "WebGL Build Support" in Unity Hub if it is missing).
Compression is set to Brotli with decompression fallback, so the build works on any static server.

To try it, serve the build folder (`python3 -m http.server`). Opening `index.html` from disk does not work.

## Later, in this order

1. **Faster loading:** configure the server to send `Content-Encoding: br` for the compressed files, then turn
   decompression fallback off.
2. **Phones:** the game has no touch controls, so it cannot be played on a phone yet. The Input System's On-Screen
   Stick and On-Screen Button components can drive the existing actions.
3. **Unity 6:** only worth it if phone browsers matter. It means upgrading the render pipeline and Cinemachine, which
   is real work. Try it on a separate branch.
4. **Automatic builds:** GitHub Actions with GameCI can build WebGL without opening the editor. It needs your Unity
   license stored as a repository secret, and activating a free Personal license there may not work any more, so check
   GameCI's current instructions first.
