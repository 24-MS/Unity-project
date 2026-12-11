using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Block : MonoBehaviour
{

	// Use this for initialization
	void Start()
	{

	}

	// Update is called once per frame
	void Update()
	{

	}

	void OnCollisionEnter(Collision collision)
	{

		

		string layerName = LayerMask.LayerToName(collision.gameObject.layer);
		if (layerName == "Ball")
		{
			GameObject textui = GameObject.Find("Score");
		int score = int.Parse(textui.GetComponent<TextMeshProUGUI>().text);
		score += 100;
		textui.GetComponent<TextMeshProUGUI>().text = score.ToString();

		Destroy(this.gameObject);
			return;
		}
	}
}
