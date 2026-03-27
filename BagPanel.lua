--继承面板基类获取背包面板
BasePanel:subClass("BagPanel")

BagPanel.content=nil
--存储当前显示的格子
BagPanel.items={}
--当前显示的格子类型
BagPanel.currentType=-1

--重写基类初始化方法
function BagPanel:Init(name)
   --调用基类初始化面板方法
   self.base.Init(self,name)
   
   if self.isInitEvent==false then
   --没有挂在UI控件的对象需要手动去查找
   self.content=self:GetControl("svBag","ScrollRect").transform:Find("Viewport"):Find("txtcontent")

   --绑定回调事件
      self:GetControl("btnClose","Button").onClick:AddListener(function()self:HideMe() end)
      self:GetControl("togEquip","Toggle").onValueChanged:AddListener(function(value)
            if value==true then             
               self:ChangeType(1)
            end 
      end)
      self:GetControl("togGem","Toggle").onValueChanged:AddListener(function(value)
            if value==true then             
               self:ChangeType(3)
            end 
      end)
      self:GetControl("togItem","Toggle").onValueChanged:AddListener(function(value)
            if value==true then
               self:ChangeType(2)
            end 
      end)      
      self.isInitEvent=true
   end 
end

--重写父类显示面板
function BagPanel:ShowMe(name)
   self.base.ShowMe(self,name)
   self.panelObj:SetActive(true)
   --如果第一次进来更新显示
   if self.currentType==-1 then
      self:ChangeType(1)
   end
end

--Toggle切换事件
function BagPanel:ChangeType(type)
    --如果类型相同就不用返回
    if self.currentType==type then
      return
    end
     --显示之前先清空之前的对象
      for i=1,#self.items do
        self.items[i]:Destroy()
      end
      --清空表格
      self.items={}
    --缓存格子信息
    local currentItems=nil
    if type==1 then
       currentItems=PlayerData.equipList
    elseif type==2 then 
       currentItems=PlayerData.itemList
    else
       currentItems=PlayerData.GemList
    end

    --创建格子
    for i=1, #currentItems do
      --根据数据创建格子对象
      local grid=ItemGrid:new()
      --实例化对象 设置位置
      -- x=(i-1)%n*w y=(i-1)/n*h   n为一行格子的数量 w h为宽高
      grid:Init(self.content,(i-1)%4*110,math.floor((i-1)/4)*110)
      --初始化信息 数量和图标   
      grid:InitData(currentItems[i])
      --存储格子信息
      table.insert(self.items,grid)
      --保存当前显示的类型
      self.currentType=type
    end
end
