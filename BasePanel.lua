--面板基类
--利用面向对象
Object:subClass("BasePanel")

--面板对象
BasePanel.panelObj=nil

--模拟字典存储UI控件
BasePanel.controls={}
--是否初始化面板事件
BasePanel.isInitEvent=false
--region 通用方法

--初始化面板
function BasePanel:Init(panelName)
   if self.panelObj==nil then
--加载面板
   self.panelObj=AssetBundleManager:LoadResource("ui",panelName)
   self.panelObj.transform:SetParent(Canvas,false) 
--通过所有UI控件的基类找到所有的UI控件
--避免找到不需要的控件通过控件命名前缀进行查找
   local allControls=self.panelObj:GetComponentsInChildren(typeof(UIBehaviour))
   for i=0,allControls.Length-1 do
       local controlName=allControls[i].name
        if string.find(controlName,"btn")~=nil or
        string.find(controlName,"tog")~=nil or
        string.find(controlName,"img")~=nil or
        string.find(controlName,"txt")~=nil or
        string.find(controlName,"sv")~=nil then
        --通过反射获取控件的类名
        local typeName=allControls[i]:GetType().Name
        --避免一个对象上出现多个控件但是只存储了一个控件的问题
        --最终的存储形式 
        --{{btnRole={Image=控件},{Button}=控件},
        -- togItem={Toggle=控件}}
        if self.controls[controlName]~=nil then
            --通过自定义索引
            self.controls[controlName][typeName]=allControls[i]
        else 
            self.controls[controlName]={[typeName]=allControls[i]}
   end
        
   end 
   end
end
end

--获取控件
function BasePanel:GetControl(name,typeName)
   if self.controls[name]~=nil then
    if self.controls[name][typeName]~=nil then
        return  self.controls[name][typeName]
    end
   end
   return nil
end

--显示面板
function BasePanel:ShowMe(name)
     self:Init(name)
     self.panelObj:SetActive(true)
end

--隐藏面板
function BasePanel:HideMe()
     self.panelObj:SetActive(false)
end
--endregion