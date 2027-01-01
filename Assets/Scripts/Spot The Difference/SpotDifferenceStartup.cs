using System.Collections;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Moves everything into place and starts the game;
/// </summary>
public class SpotDifferenceStartup : MonoBehaviour
{
    [SerializeField] private Image[] movers; //0 is title, 1 is left, 2 is right, 3 is middle, 4 is GO
    [SerializeField] private Vector3[] initialPos; //Just for bg left and right
    [SerializeField] private Vector3[] finalPos;

    private float speedUp;

    private void Start()
    {
        //Initialize vars
        speedUp = DifficultyManager.i.gameSpeed;

        //Set screens aside
        movers[1].transform.localPosition = initialPos[0];
        movers[2].transform.localPosition = initialPos[1];

        //Set Visiblities
        movers[3].enabled = false;
        movers[4].enabled = false;

        //Scale down title
        movers[0].transform.localScale = Vector3.one * 0.01f; //Start tiny
        movers[3].transform.localScale = Vector3.one * 0.01f;
        movers[4].transform.localScale = Vector3.one * 0.01f;

        //Run the show
        StartCoroutine(startUpSequence());
    }

    private IEnumerator startUpSequence()
    {
        //Scale up title
        while (movers[0].transform.localScale != Vector3.one)
        {
            yield return null;
            movers[0].transform.localScale += Vector3.one * Mathf.Min(Time.deltaTime * 2, 1 - movers[0].transform.localScale.x) ; //Take one second to scale up
        }

        //Move panels to middle and make the break appear
        while (movers[1].transform.localPosition != finalPos[0])
        {
            Vector3 newLeftPos = Vector3.MoveTowards(movers[1].transform.localPosition, finalPos[0], 250f * Time.deltaTime * 2 * speedUp);

            movers[1].transform.localPosition = newLeftPos;
            //Adjustment for right panel
            newLeftPos.x *= -1;
            movers[2].transform.localPosition = newLeftPos;
            yield return null;
        }

        //All done, make break appear
        movers[3].enabled = true;
        while (movers[3].transform.localScale != Vector3.one)
        {
            yield return null;
            movers[3].transform.localScale += Vector3.one * Mathf.Min(Time.deltaTime * 2 * speedUp, 1 - movers[3].transform.localScale.x); //Take 0.5s * game speed
        }

        //"GO!" text
        movers[4].enabled = true;
        while (movers[4].transform.localScale != Vector3.one)
        {
            yield return null;
            movers[4].transform.localScale += Vector3.one * Mathf.Min(Time.deltaTime * 2 * speedUp, 1 - movers[4].transform.localScale.x); //Take 0.5s * game speed
        }
        yield return new WaitForSeconds(1 / speedUp);
        movers[4].enabled = false;

        //Start the game
    }
}
