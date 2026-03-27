using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Events;
using XLua;
namespace Assets.Scripts
{
    /// <summary>
    /// AB包管理器
    /// </summary>
    [LuaCallCSharp]
    public class AssetBundleManager:SingletonAutoMono<AssetBundleManager>
    {
        //存储加载过的AB的字典
        private Dictionary<string, AssetBundle> ABDict = new();
        //缓存主包
        private AssetBundle mainAB = null;
        //缓存主包中的依赖文件
        private AssetBundleManifest manifest = null;
        //缓存存储路径
        private string PathUrl => Application.streamingAssetsPath+"/";
        //缓存主包名字
        private string MainABName 
        {
            get {
#if UNITY_IOS
return "IOS";
#elif UNITY_ANDROID
return "Android";
#else
                return "PC";
#endif
            }
        }

        #region 同步加载AB包资源

        /// <summary>
        /// 加载AB包
        /// </summary>
        /// <param name="abName"></param>
        public void LoadAB(string abName)
        {
            //加载主包
            if (mainAB == null)
            {
                mainAB = AssetBundle.LoadFromFile(PathUrl + MainABName);
                //加载依赖配置文件
                manifest = mainAB.LoadAsset<AssetBundleManifest>("AssetBundleManifest");
            }

            AssetBundle ab = null;

            //加载依赖包
            string[] abNames = manifest.GetAllDependencies(abName);
            foreach (var name in abNames)
            {
                if (!ABDict.ContainsKey(name))
                {
                    ab = AssetBundle.LoadFromFile(PathUrl + name);
                    ABDict.Add(name, ab);
                }
            }

            //加载需要使用的ab包
            if (!ABDict.ContainsKey(abName))
            {
                ab = AssetBundle.LoadFromFile(PathUrl + abName);
                ABDict.Add(abName, ab);
            }
        }
        /// <summary>
        /// 同步加载AB包资源 不指定类型
        /// </summary>
        public Object LoadResource(string abName,string resName)
        {
            LoadAB(abName);
            //加载需要的资源
            //如果资源是GameObject类型则实例化再返回出去
           Object obj=ABDict[abName].LoadAsset(resName);
            if (obj is GameObject)
                return Instantiate(obj);
            else
                return obj;
        }
        /// <summary>
        /// 同步加载AB包资源 指定类型
        /// </summary>
        /// <param name="abName"></param>
        /// <param name="resName"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        public Object LoadResource(string abName,string resName,System.Type type)
        {
            LoadAB(abName);
            //加载需要的资源
            //如果资源是GameObject类型则实例化再返回出去
            Object obj = ABDict[abName].LoadAsset(resName,type);
            if (obj is GameObject)
                return Instantiate(obj);
            else
                return obj;
        }
        /// <summary>
        /// 通过泛型加载AB包资源 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="abName"></param>
        /// <param name="resName"></param>
        /// <returns></returns>
        public T LoadResource<T>(string abName, string resName)where T:Object
        {
            LoadAB(abName);
            //加载需要的资源
            //如果资源是GameObject类型则实例化再返回出去
            T obj = ABDict[abName].LoadAsset<T>(resName);
            if (obj is GameObject)
                return Instantiate(obj);
            else
                return obj;
        }

        #endregion

        #region 异步加载AB包资源

        /// <summary>
        /// 异步加载AB包中的资源 不指定类型
        /// </summary>
        public void LoadResourceAsync(string abName,string resName,UnityAction<Object>callBack)
        {
            StartCoroutine(LoadResourceAsyncCoroutine(abName,resName,callBack));
        }
        IEnumerator LoadResourceAsyncCoroutine(string abName,string resName,UnityAction<Object> callBack)
        {
            LoadAB(abName);
            AssetBundleRequest abres= ABDict[abName].LoadAssetAsync(resName);
            yield return abres;
            if (abres.asset is GameObject)
                callBack?.Invoke(Instantiate(abres.asset));
            else
                callBack?.Invoke(abres.asset);
        }
        
        /// <summary>
        /// 异步加载AB包中资源 指定类型
        /// </summary>
        /// <param name="abName"></param>
        /// <param name="resName"></param>
        /// <param name="type"></param>
        /// <param name="callBack"></param>
        public void LoadResourceAsync(string abName,string resName,System.Type type, UnityAction<Object> callBack)
        {
            StartCoroutine(LoadResourceAsyncCoroutine(abName, resName, type, callBack));
        }
        IEnumerator LoadResourceAsyncCoroutine(string abName, string resName, System.Type type,UnityAction<Object> callBack)
        {
            LoadAB(abName);
            AssetBundleRequest abres = ABDict[abName].LoadAssetAsync(resName,type);
            yield return abres;
            if (abres.asset is GameObject)
                callBack?.Invoke(Instantiate(abres.asset));
            else
                callBack?.Invoke(abres.asset);
        }

        /// <summary>
        /// 通过泛型异步加载AB包中的资源 
        /// </summary>
        public void LoadResourceAsync<T>(string abName, string resName, UnityAction<T> callBack)where T:Object
        {
            StartCoroutine(LoadResourceAsyncCoroutine<T>(abName, resName, callBack));
        }
        IEnumerator LoadResourceAsyncCoroutine<T>(string abName, string resName, UnityAction<T> callBack)where T:Object
        {
            LoadAB(abName);
            AssetBundleRequest abres = ABDict[abName].LoadAssetAsync<T>(resName);
            yield return abres;
            if (abres.asset is GameObject)
                callBack?.Invoke(Instantiate(abres.asset)as T);
            else
                callBack?.Invoke(abres.asset as T);
        }
        #endregion

        #region AB包资源卸载

        /// <summary>
        /// 卸载单个包
        /// </summary>
        /// <param name="abName"></param>
        public void UnLoad(string abName)
        {
            if (ABDict.ContainsKey(abName))
            {
                ABDict[abName].Unload(false);
                ABDict.Remove(abName);
            }
        }
        /// <summary>
        /// 卸载所有包
        /// </summary>
        public void UnLoadAll()
        {
            AssetBundle.UnloadAllAssetBundles(false);
            ABDict.Clear();
            mainAB = null;
            manifest = null;
        }
        #endregion
    }
}
