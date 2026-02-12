using UnityEngine;
using UnityEngine.SceneManagement;

public class Navegacion : MonoBehaviour
{
    public void IrAEscenario2()
    {
        SceneManager.LoadScene("Escenario2_2");
    }

    public void IrAMain()
    {
        SceneManager.LoadScene("Main");
    }
}
