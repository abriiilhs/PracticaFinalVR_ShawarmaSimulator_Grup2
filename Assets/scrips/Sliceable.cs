using UnityEngine;

public class Sliceable : MonoBehaviour
{
    [SerializeField] GameObject tomaquet_sencer;
    [SerializeField] GameObject tomaquet_tallat;
    bool isSliced;

    public void Slice(Vector3 knifeVelocity)
    {
        if (isSliced) return;
        isSliced = true;

        tomaquet_sencer.SetActive(false);
        tomaquet_tallat.SetActive(true);
    }
}
