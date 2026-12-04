using UnityEngine;

public class PlayerInteractor : MonoBehaviour
{
    [SerializeField] private float range;

    private float holdTimer;
    private IInteractable current;

    private void Update()
    {
    }

    private IInteractable FindInteractable()
    {
        return null;
    }
}
