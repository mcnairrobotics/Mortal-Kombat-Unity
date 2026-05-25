using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//[ExecuteInEditMode]
public class colorSwap : MonoBehaviour
{
    public Color In0;
    public Color In1;
    public Color In2;
    public Color In3;
    public Color Out0;
    public Color Out1;
    public Color Out2;
    public Color Out3;

    Material _mat;
    // Start is called before the first frame update
    void OnEnable()
    {
        _mat = gameObject.GetComponent<SpriteRenderer>().material;
        _mat.SetColor("_In0", In0);
        _mat.SetColor("_Out0", Out0);
        _mat.SetColor("_In1", In1);
        _mat.SetColor("_Out1", Out1);
        _mat.SetColor("_In2", In2);
        _mat.SetColor("_Out2", Out2);
        _mat.SetColor("_In3", In3);
        _mat.SetColor("_Out3", Out3);

    }

}
