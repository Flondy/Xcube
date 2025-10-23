using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Movement : MonoBehaviour
{
	public float fC;

	// Use this for initialization
	void Start ()
	{
		
	}
	
	// Update is called once per frame
	void Update ()
	{









		//ERST BEWEGEN WENN BUTTON LOSGELASSEN
		if (Input.GetKeyUp (KeyCode.UpArrow)) {			
			//PROBIEREN NACH VORNE ZU BEWEGEN
			this.gameObject.GetComponent<Rigidbody> ().AddForce (transform.forward * fC);
		}

		if (Input.GetKeyUp (KeyCode.DownArrow)) {			//HINTEN
			this.gameObject.GetComponent<Rigidbody> ().AddForce (transform.forward * -fC);
		}

		if (Input.GetKeyUp (KeyCode.LeftArrow)) {			//LINKS
			this.gameObject.GetComponent<Rigidbody> ().AddForce (transform.right * -fC);
		}


		if (Input.GetKeyUp (KeyCode.RightArrow)) {			//RECHTS
			this.gameObject.GetComponent<Rigidbody> ().AddForce (transform.right * fC);
		}

	}
}
