using Assets.Scripts;
using System;
using System.IO;
using UnityEngine;
using XLua;
/// <summary>
/// Lua管理类
/// 提供lua相关接口
/// 确保实例唯一
/// </summary>

public class LuaManager : BaseManager<LuaManager>
{
    private LuaEnv luaEnv; 
    /// <summary>
    /// 获取Lua中的全局变量表
    /// </summary>
    public LuaTable Global 
    {
        get { return luaEnv.Global; }
    }

    /// <summary>
    /// 初始化
    /// </summary>
    public void Init()
    {
        //避免重复初始化
        if (luaEnv != null) return;
        luaEnv = new LuaEnv();

        //添加自定义加载器
        //目的是为了在加载文件时能够正确的找到文件路径
        luaEnv.AddLoader(MyCustomLoader);
        luaEnv.AddLoader(MyCustomABLoader);
    }

    #region 自定义lua文件加载器

    /// <summary>
    /// 脚本文件自定义加载器
    /// </summary>
    /// <param name="filepath"></param>
    /// <returns></returns>
    /// <exception cref="NotImplementedException"></exception>
    private byte[] MyCustomLoader(ref string filepath)
    {
        //组装绝对路径
        string path = Application.dataPath + "/Lua/" + filepath + ".lua";
        //读取lua文件
        if (File.Exists(path))
        {
           return File.ReadAllBytes(path);
        }
        else
        {
            Debug.Log("文件路径不存在，请检查路径是否正确"+filepath);
        }
        return null;
    }
    /// <summary>
    /// 从AB包中加载lua文件
    /// </summary>
    /// <param name="filepath"></param>
    /// <returns></returns>
    private byte[] MyCustomABLoader(ref string filepath)
    {
        //通过AB包管理器加载
      var textAsset= AssetBundleManager.GetInstance().LoadResource<TextAsset>("lua", filepath + ".lua");
        if (textAsset != null)
            return textAsset.bytes;
        else
            Debug.Log("[MyCustomABLoader]加载失败："+filepath);
        return null;
    }
    #endregion

    /// <summary>
    /// Executes a Lua script file by constructing the require statement and calling DoString
    /// </summary>
    /// <param name="fileName">The name of the Lua file (without extension) to execute</param>
    public void DoLuaFile(string fileName)
    {
        DoString(string.Format("require('{0}')", fileName));
    }
    /// <summary>
    /// ִ��Lua�ű�
    /// </summary>
    public void DoString(string str)
    {
        if (luaEnv == null)
        {
            Debug.Log("LuaManager还未初始化，请先调用Init方法");
            return;
        }
        luaEnv.DoString(str);
    }
    /// <summary>
    /// �ͷŵ�û�����õĶ���
    /// </summary>
    public void Tick()
    {
        if (luaEnv == null)
        {
            Debug.Log("LuaManager还未初始化，请先调用Init方法");
            return;
        }
        luaEnv.Tick();
    }
    /// <summary>
    /// ����Lua������
    /// </summary>
    public void Dispose()
    {
        if (luaEnv == null)
        {
            Debug.Log("������δ��ʼ�������Ѿ�������");
            return;
        }
        luaEnv.Dispose();
        luaEnv = null;
    }
}
