using UnityEngine;
using System.Collections.Generic;
using System.IO;
using System.Text;

public class PointCloudRenderer : MonoBehaviour
{
    public int maxChunkSize = 65535;
    public float pointSize = 0.005f;
    public GameObject pointCloudElem;
    public Material pointCloudMaterial;

    List<GameObject> elems;

    void Start()
    {
        elems = new List<GameObject>();
        UpdatePointSize();
    }

    void Update()
    {
        if (transform.hasChanged)
        {
            UpdatePointSize();
            transform.hasChanged = false;
        }
    }

    public void UpdatePointSize()
    {
        pointCloudMaterial.SetFloat("_PointSize", pointSize);
    }

    public void Render(Vector3[] arrVertices, Color pointColor)
    {
        int nPoints, nChunks;
        if (arrVertices == null)
        {
            nPoints = 0;
            nChunks = 0;
        }
        else
        {
            nPoints = arrVertices.Length;
            nChunks = 1 + nPoints / maxChunkSize;
        }

        if (elems.Count < nChunks)
            AddElems(nChunks - elems.Count);
        if (elems.Count > nChunks)
            RemoveElems(elems.Count - nChunks);

        int offset = 0;
        for (int i = 0; i < nChunks; i++)
        {
            int nPointsToRender = System.Math.Min(maxChunkSize, nPoints - offset);

            ElemRenderer renderer = elems[i].GetComponent<ElemRenderer>();
            renderer.UpdateMesh(arrVertices, nPointsToRender, offset, pointColor);

            offset += nPointsToRender;
        }
    }

    void AddElems(int nElems)
    {
        for (int i = 0; i < nElems; i++)
        {
            GameObject newElem = Instantiate(pointCloudElem);
            newElem.transform.parent = transform;
            newElem.transform.localPosition = Vector3.zero;
            newElem.transform.localRotation = Quaternion.identity;
            newElem.transform.localScale = Vector3.one;

            elems.Add(newElem);
        }
    }

    void RemoveElems(int nElems)
    {
        for (int i = 0; i < nElems; i++)
        {
            Destroy(elems[0]);
            elems.RemoveAt(0);
        }
    }

    /// <summary>
    /// Salva la nuvola di punti in un file .csv (x,y,z)
    /// </summary>
    public void SavePointCloud()
    {
        List<Vector3> allPoints = new List<Vector3>();

        // Raccoglie i punti da tutti gli elementi della nuvola di punti
        foreach (var elem in elems)
        {
            ElemRenderer renderer = elem.GetComponent<ElemRenderer>();
            if (renderer != null)
            {
                allPoints.AddRange(renderer.GetVertices());
            }
        }

        if (allPoints.Count == 0)
        {
            Debug.LogWarning("No points to save!");
            return;
        }

        StringBuilder sb = new StringBuilder();

        // Intestazione del file CSV
        sb.AppendLine("x,y,z");

		foreach (var point in allPoints)
		{
			sb.AppendLine(string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0},{1},{2}", point.x, point.y, point.z));
		}

        // Percorso di salvataggio su HoloLens (formato CSV)
        string filePath = Path.Combine(Application.persistentDataPath, "pointcloud.csv");
        File.WriteAllText(filePath, sb.ToString());

        Debug.Log("Point cloud saved at: " + filePath);
    }
}
