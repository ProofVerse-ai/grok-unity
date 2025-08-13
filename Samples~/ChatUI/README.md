
# ChatUI Sample (TextMeshPro)

A minimal in-Editor chat panel using TMP.

## Setup
1. Import this sample via **Window → Package Manager → Grok for Unity → Samples → ChatUI → Import**.
2. Create a Canvas (Screen Space - Overlay).
3. Add:
   - `TMP_InputField` (bottom), anchor to bottom.
   - `Button` labeled **Send** next to input.
   - `ScrollView` (middle) with a `TMP_Text` child for the transcript.
4. Add the `ChatUI` component to an empty GameObject and assign:
   - `inputField` → your TMP_InputField
   - `sendButton` → your Send Button
   - `scrollRect` → your ScrollView
   - `transcript` → the TMP_Text inside the ScrollView

Hit **Play**. Type a message and press **Send**.

> Tip: Turn this hierarchy into a **Prefab** and drop it into scenes.
