using UnityEngine;
using UnityEditor;

public class AutoTerrainPainter : EditorWindow
{
    public Terrain terrain;

    [MenuItem("Tools/Auto Terrain Painter")]
    public static void OpenWindow()
    {
        GetWindow<AutoTerrainPainter>("Terrain Painter");
    }

    void OnGUI()
    {
        terrain = (Terrain)EditorGUILayout.ObjectField(
            "Terrain", terrain, typeof(Terrain), true);

        if (GUILayout.Button("Paint Terrain"))
        {
            PaintTerrain();
        }
    }

    void PaintTerrain()
    {
        if (terrain == null)
        {
            Debug.LogError("Assign a terrain first.");
            return;
        }

        TerrainData data = terrain.terrainData;

        if (data.terrainLayers.Length != 4)
        {
            Debug.LogError("Exactly 4 terrain layers required.");
            return;
        }

        Undo.RegisterCompleteObjectUndo(data, "Paint Terrain");

        int width = data.alphamapWidth;
        int height = data.alphamapHeight;

        float[,,] textures = new float[height, width, 4];

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                float nx = (float)x / (width - 1);
                float ny = (float)y / (height - 1);

                float slope = data.GetSteepness(nx, ny);

                float noise = Mathf.PerlinNoise(
                    nx * 80f, ny * 80f);

                float sand = 1f -
                    Mathf.SmoothStep(0f, 1f, slope / 10f);

                sand *= noise;

                float gravel = Mathf.SmoothStep(
                    0f, 1f,
                    Mathf.InverseLerp(10f, 25f, slope));

                float rock = Mathf.SmoothStep(
                    0f, 1f,
                    Mathf.InverseLerp(25f, 40f, slope));

                gravel *= 1f - rock;

                float dirt = Mathf.Max(
                    0f, 1f - sand - gravel - rock);

                float total = dirt + sand + gravel + rock;

                textures[y, x, 0] = dirt / total;
                textures[y, x, 1] = sand / total;
                textures[y, x, 2] = gravel / total;
                textures[y, x, 3] = rock / total;
            }
        }

        data.SetAlphamaps(0, 0, textures);

        EditorUtility.SetDirty(data);

        Debug.Log("Terrain painting complete!");
    }
}