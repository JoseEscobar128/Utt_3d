using UnityEngine;

public class Apagador : MonoBehaviour
{
    public Light foco;
    private bool isOn = false;

    void Start()
    {
        if (foco == null)
        {
            foco = GetComponentInChildren<Light>();
        }

        if (foco != null)
        {
            foco.intensity = 0f;
        }
    }

    public void ToggleLight()
    {
        if (foco != null)
        {
            if (isOn)
            {
                foco.intensity = 0f;
                isOn = false;
            }
            else
            {
                foco.intensity = 100f;
                isOn = true;
            }
        }
    }
}
