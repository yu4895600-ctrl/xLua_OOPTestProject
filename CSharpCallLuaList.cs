using System;
using System.Collections.Generic;
using UnityEngine;
using XLua;
public static class CSharpCallLuaList
{
    [CSharpCallLua]
    public static List<Type> CSharpCallLualist = new List<Type>();
}
