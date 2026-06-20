using UnityEngine;
using UnityEngine.UI;

public class ReferenceWidget : MonoBehaviour
{
	[SerializeField]
	private RawImage rawImage;

	private void OnEnable()
	{
		GameManager.OnTextureReady += OnTextureReady;
	}

	private void OnDisable()
	{
		GameManager.OnTextureReady -= OnTextureReady;
	}

	private void OnTextureReady(object sender, Texture texture)
	{
		rawImage.texture = texture;
	}

	// Start is called once before the first execution of Update after the MonoBehaviour is created
	void Start()
	{

	}

	// Update is called once per frame
	void Update()
	{

	}
}
