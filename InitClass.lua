--常用别名
--准备之前导入的脚本

--面相对象相关脚本
require("Object")
--字符串拆分
require("SplitTools")
--Json解析
Json=require("JsonUtility")

--Unity相关
GameObject=CS.UnityEngine.GameObject
Resources=CS.UnityEngine.Resources
Transform=CS.UnityEngine.Transform
RectTransform=CS.UnityEngine.RectTransform
TextAsset=CS.UnityEngine.TextAsset
--图集相关类
SpriteAtlas=CS.UnityEngine.U2D.SpriteAtlas

Vector3=CS.UnityEngine.Vector3
Vector2=CS.UnityEngine.Vector2

--UI相关的
UI=CS.UnityEngine.UI
Image=UI.Image
Button=UI.Button
Text=UI.Text
TextMeshPro=CS.TMPro.TextMeshProUGUI
Toggle=UI.Toggle
ScrollRect=UI.ScrollRect
UIBehaviour=CS.UnityEngine.EventSystems.UIBehaviour

--自定义C#相关的类
--AB管理器的单例对象

AssetBundleManager=CS.Assets.Scripts.AssetBundleManager.GetInstance()

--获取场景中的Canvas对象
Canvas=GameObject.Find("Canvas").transform
