using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LigneForme : MonoBehaviour
{
    public LineRenderer LR;
    public Transform hamecon, perso;

    private void Start()
    {
        LR.SetPosition(0, perso.position);
    }
    void Update()
    {
        DrawLine();
    }
    public void DrawLine()
    {
        LR.SetPosition(1, hamecon.position);
    }
}
