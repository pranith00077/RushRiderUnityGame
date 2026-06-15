using UnityEngine;

public class CarBoostFireFX : MonoBehaviour
{
    public GameObject[] boostExhaustEffects;

    void Start()
    {
        StopFire();
    }

    public void StartFire()
    {
        for (int i = 0; i < boostExhaustEffects.Length; i++)
        {
            if (boostExhaustEffects[i] != null)
            {
                boostExhaustEffects[i].SetActive(true);

                ParticleSystem ps = boostExhaustEffects[i].GetComponent<ParticleSystem>();
                if (ps != null)
                {
                    ps.Play();
                }
            }
        }
    }

    public void StopFire()
    {
        for (int i = 0; i < boostExhaustEffects.Length; i++)
        {
            if (boostExhaustEffects[i] != null)
            {
                ParticleSystem ps = boostExhaustEffects[i].GetComponent<ParticleSystem>();
                if (ps != null)
                {
                    ps.Stop();
                }

                boostExhaustEffects[i].SetActive(false);
            }
        }
    }
}