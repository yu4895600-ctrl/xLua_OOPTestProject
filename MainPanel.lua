--继承面板基类获取面板
BasePanel:subClass("MainPanel")

--重写基类初始化方法
function MainPanel:Init(name)
    --调用基类初始化方法
    self.base.Init(self,name)
    --添加事件监听
    --使用匿名函数的方式添加监听事件在函数内部调用对应的方法
    --如果使用self:BtnRoleClick添加监听事件的话内部就无法使用self访问其他变量
    if self.isInitEvent==false then
    print(self:GetControl("btnRole","Image"))
    self:GetControl("btnRole","Button").onClick:AddListener(function() self:BtnRoleClick()end)
    self:GetControl("btnSkill","Button").onClick:AddListener(function() self:BtnSkillClick()end)
    self.isInitEvent=true
    end
end

--BtnRole点击事件
function MainPanel:BtnRoleClick()
print("点击角色按钮")
end
--BtnSkill点击事件
function MainPanel:BtnSkillClick()
print("打开背包！")
BagPanel:ShowMe("BagPanel")
end