using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Rendering.DebugUI.Table;

public class GameManager : MonoBehaviour
{
	public static event EventHandler<Texture> OnTextureReady;

	private const float TILE_MOVEMENT_SPEED = 5f;
	const float TILE_SPACING = 0.05f;

	[SerializeField]
	private int NumRows = 4;

	[SerializeField]
	private int NumCols = 4;

	[SerializeField]
	private float CellWidth = 2.0f;

	[SerializeField]
	private Texture texture;

	[SerializeField]
	private GameObject TilePrefab;

	[SerializeField]
	private LayerMask tileLayer;

	private List<Tile> tiles;

	private Tile lastTile;
	private int currentHoleRow;
	private int currentHoleCol;
	private bool isMoving;

	public void Shuffle()
	{
		int n = tiles.Count;
		while (n > 1)
		{
			n--;
			int k = UnityEngine.Random.Range(0, n + 1);
			SwapTilePositions(k, n);
		}
	}

	private void SwapTilePositions(int k, int n)
	{
		var row = tiles[k].GetCurrentRow();
		var col = tiles[k].GetCurrentCol();

		tiles[k].SetCurrentTile(tiles[n].GetCurrentRow(), tiles[n].GetCurrentCol());
		tiles[n].SetCurrentTile(row, col);
	}

	private void ShuffleTiles()
	{
		//Shuffle();
		//tiles.Shuffle();
		tiles.Where(tile => tile.GetCurrentRow() == 0 && tile.GetCurrentCol() == 2).ToList().ForEach(tile => tile.SetCurrentTile(0, 3));
		currentHoleCol = 2;
	}

	private void OnEnable()
	{
		InputManager.OnClick += OnClick;
	}

	private void OnDisable()
	{
		InputManager.OnClick -= OnClick;
	}

	private Tile GetClickedTile(Vector2 mousePosition)
	{
		var ray = FindAnyObjectByType<Camera>().ScreenPointToRay(mousePosition);

		if (Physics.Raycast(ray, out RaycastHit hit, 100f, tileLayer) && hit.collider.TryGetComponent(out Tile tile))
		{
			return tile;
		}

		return null;
	}


	private void OnClick(object sender, Vector2 mousePosition)
	{
		if (isMoving)
		{
			return;
		}

		var tile = GetClickedTile(mousePosition);

		if (tile != null)
		{
			Debug.Log("tile clicked " + tile.name);
		}
		if (tile != null && IsNeighbourWithHole(tile))
		{
			MoveTile(tile);
		}
	}

	private bool IsNeighbourWithHole(Tile tile)
	{
		return (Mathf.Abs(tile.GetCurrentRow() - currentHoleRow) + Mathf.Abs(tile.GetCurrentCol() - currentHoleCol)) == 1;
	}

	private void MoveTile(Tile tile)
	{
		StartCoroutine(MoveTileCoroutine(tile));
	}

	private bool IsGameWon()
	{
		return tiles.Count(tile => tile.IsInPlace()) == tiles.Count;
	}

	private IEnumerator MoveTileCoroutine(Tile tile)
	{
		isMoving = true;
		var currentRow = tile.GetCurrentRow();
		var currentCol = tile.GetCurrentCol();
		var origin = tile.transform.position;
		var destination = GetTilePosition(currentHoleRow, currentHoleCol);
		var direction = (destination - origin).normalized;
		while((destination - tile.transform.position).sqrMagnitude > 0.1)
		{
			tile.transform.position = tile.transform.position + TILE_MOVEMENT_SPEED * Time.deltaTime * direction;
			yield return null;
		}

		tile.transform.position = destination;

		tile.SetCurrentTile(currentHoleRow, currentHoleCol);
		currentHoleRow = currentRow;
		currentHoleCol = currentCol;

		if (IsGameWon())
		{
			lastTile.Show();
			lastTile.SetCurrentTile(currentHoleRow, currentHoleCol);
			lastTile.transform.position = GetTilePosition(currentHoleRow, currentHoleCol);
			Debug.Log("game won");
		}

		isMoving = false;
	}

	// Start is called once before the first execution of Update after the MonoBehaviour is created
	void Start()
	{
		tiles = new();

		InitializeGame();
	}

	public void ClearTiles()
	{
		const float TILE_DESTRUCTION_TIME = 0.1f;

		foreach (var tile in tiles)
		{
			Destroy(tile, TILE_DESTRUCTION_TIME);
		}

		tiles.Clear();
		lastTile = null;
	}

	public void InitializeGame()
	{
		OnTextureReady?.Invoke(this, texture);

		isMoving = false;
		currentHoleRow = 0;
		currentHoleCol = NumCols - 1;

		ClearTiles();
		for (int row = 0; row < NumRows; row++)
		{
			for (int col = 0; col < NumCols; col++)
			{
				var tile = Instantiate(TilePrefab).GetComponent<Tile>();
				tile.Init(texture, NumRows, NumCols, row, col);
				if (row == 0 && col == NumCols - 1)
				{
					lastTile = tile;
				}
				else
				{
					tiles.Add(tile);
				}
			}
		}

		lastTile.Hide();

		ShuffleTiles();

		/*
		int k = 0;
		for (int row = 0; row < NumRows; row++)
		{
			for (int col = 0; col < NumCols; col++)
			{
				if (!(row == 0 && col == NumCols - 1))
				{
					var tile = tiles[k];
					tile.SetCurrentTile(row, col);

					tile.transform.position = GetTilePosition(row, col);
					k++;
				}
			}
		}
		*/

		tiles.ForEach(tile => {
			var row = tile.GetCurrentRow();
			var col = tile.GetCurrentCol();

			tile.transform.position = GetTilePosition(row, col);
		});
	}

	private Vector3 GetTilePosition(int row, int col)
	{
		return new Vector3(col, 0, row) * (CellWidth + TILE_SPACING);
	}

	// Update is called once per frame
	void Update()
	{

	}
}
