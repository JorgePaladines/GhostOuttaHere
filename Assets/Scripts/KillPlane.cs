using UnityEngine;

public class KillPlane : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.GetComponent<IPossessable>() != null && other.gameObject.GetComponent<IPossessable>() == Possessor.Instance.CurrentPossession)
        {
            //Debug.Log(other.gameObject.name);
            GameManager.Instance.LoseGame();
            gameObject.SetActive(false);
        }
    }
}
