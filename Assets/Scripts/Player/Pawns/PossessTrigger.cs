using UnityEngine;

public class PossessTrigger : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (!other.isTrigger) return;
        if (other.gameObject.layer != LayerMask.NameToLayer("PossessionTrigger")) return;

        // Check the collider's GameObject and parent hierarchy for IPossessable
        IPossessable possessable = other.GetComponentInParent<IPossessable>();
        if (possessable != null)
        {
            Possessor.Instance.Possess(possessable);
            other.enabled = false;
        }
    }
}
