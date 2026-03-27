--继承Object获得new和subClass方法
--获取创建对象和继承
Object:subClass("ItemGrid")

--region 成员变量
ItemGrid.obj=nil
ItemGrid.IconImage=nil
ItemGrid.countText=nil
--endregion

-- region 成员函数

--实例化格子对象
function ItemGrid:Init(father,posX,posY)
       --实例化格子对象
       self.obj=AssetBundleManager:LoadResource("ui","ItemGrid",typeof(GameObject))
       --设置父对象
      self.obj.transform:SetParent(father,false)
      --设置格子坐标
      --格子坐标公式
      -- x=(i-1)%n*W  y=(i-1)/n*H  n为一行多少个格子 w h分别为宽和高
      self.obj.transform.localPosition=Vector3(posX,posY,0)
      --找控件
      self.IconImage=self.obj.transform:Find("imgIcon"):GetComponent(typeof(Image))
      self.countText=self.obj.transform:Find("txtcount"):GetComponent(typeof(TextMeshPro))     
end
--初始化格子信息
function ItemGrid:InitData(data)
      --通过道具id从配置中读取图标信息
      local Icondata=ItemData[data.id]
      --获取data中图标信息
      --根据图标名字拆分出图标的真实名称
      local str=string.split(Icondata.icon,"_")
      --加载图集
      local spriteAtlas= AssetBundleManager:LoadResource("ui",str[1],typeof(SpriteAtlas))
      --从图集中加载对应资源
      self.IconImage.sprite=spriteAtlas:GetSprite(str[2])
      --设置数量
      self.countText.text=data.num
end
--清空当前的格子
function ItemGrid:Destroy()
  GameObject.Destroy(self.obj)
  self.obj=nil
end
-- endregion