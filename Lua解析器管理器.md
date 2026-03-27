### 自定义Lua文件加载器

- 当执行DoString()方法执行lua脚本时会先查找自定义加载方法，如果找不到再去执行默认加载方法；
- 在LuaEnv(虚拟机)中存在一个列表存储自定义的加载方法CustomLoader，本质上是返回值为字节数组的委托；
#### 自定义lua文件加载方法

- 本地加载：通过ReadAllBytes(paht)方法返回字节数组；
- AB包加载：先通过AB包管理器加载TextAsset类型的文本文件，然后再转字节数组返回出去；
### Tick帧同步机制

- 通常在Unity的Update函数中使用，确保Lua逻辑与Unity帧率同步；
### Dispose资源释放与清理

- 释放Lua虚拟机资源：回收GC对象、解除C#与Lua绑定的引用；
- 防止内存泄漏：尤其是C#中delegate和callBack持有函数的引用；