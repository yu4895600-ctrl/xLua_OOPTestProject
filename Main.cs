using UnityEngine;

public class Main : MonoBehaviour
{

    void Start()
    {
        LuaManager.GetInstance().Init();
        LuaManager.GetInstance().DoLuaFile("Main");
    }
}
