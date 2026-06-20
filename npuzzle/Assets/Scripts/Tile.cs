using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(MeshRenderer))]
public class Tile : MonoBehaviour
{
	private int originalRow;
	private int originalCol;

	private int currentRow;
	private int currentCol;

	public void Init(Texture tex, int numRows, int numCols, int row, int col)
	{
		var shader = Shader.Find("Custom/TileShader");
		var mat = new Material(shader);
		mat.mainTextureScale = new Vector2(4f, 4f);
		mat.mainTextureOffset = new Vector2(-2.5f, -2f);
		mat.mainTexture = tex;
		mat.SetFloat("_NumRows", numRows);
		mat.SetFloat("_NumCols", numCols);
		mat.SetFloat("_Row", row);
		mat.SetFloat("_Col", col);

		originalRow = row;
		originalCol = col;

		SetCurrentTile(row, col);

		var meshRenderer = GetComponent<MeshRenderer>();
		Material[] newMaterials = meshRenderer.materials;
		newMaterials[0] = mat;
		meshRenderer.materials = newMaterials;
	}

	public void SetCurrentTile(int row, int col)
	{
		currentRow = row;
		currentCol = col;
	}

	public void Hide()
	{
		gameObject.SetActive(false);
	}
	public void Show()
	{
		gameObject.SetActive(true);
	}

	public int GetCurrentRow() => currentRow;
	public int GetCurrentCol() => currentCol;

	public bool IsInPlace() => currentRow == originalRow && currentCol == originalCol;
}
