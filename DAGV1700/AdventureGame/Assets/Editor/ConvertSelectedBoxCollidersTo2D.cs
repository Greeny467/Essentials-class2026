using UnityEditor;
using UnityEngine;

public static class ConvertSelectedBoxCollidersTo2D
{
    [MenuItem("Tools/Convert Selected BoxColliders to 2D")]
    private static void ConvertSelected()
    {
        int convertedCount = 0;

        foreach (GameObject go in Selection.gameObjects)
        {
            BoxCollider box3D = go.GetComponent<BoxCollider>();
            if (box3D == null) continue;

            Undo.RegisterCompleteObjectUndo(go, "Convert BoxCollider to BoxCollider2D");

            Vector3 center = box3D.center;
            Vector3 size = box3D.size;
            Vector3 lossyScale = go.transform.lossyScale;
            bool isTrigger = box3D.isTrigger;

            Undo.DestroyObjectImmediate(box3D);

            BoxCollider2D box2D = Undo.AddComponent<BoxCollider2D>(go);
            box2D.offset = new Vector2(center.x, center.y);
            box2D.size = new Vector2(size.x, size.y);
            box2D.isTrigger = isTrigger;

            // If your 2D plane is on XZ instead of XY, swap y for z above.
            _ = lossyScale;
            convertedCount++;
        }

        Debug.Log($"Converted {convertedCount} BoxCollider(s) to BoxCollider2D.");
    }
}

