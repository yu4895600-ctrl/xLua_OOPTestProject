--存储玩家道具信息
PlayerData={}
PlayerData.equipList={}--装备列表
PlayerData.itemList={}--物品列表
PlayerData.GemList={}--宝石列表    

--玩家数据初始化方法
function PlayerData:Init()
    --不管是存储存本地还是存服务器玩家数据都只需要存储ID和数量
    table.insert(self.equipList,{id=1,num=1})
    table.insert(self.equipList,{id=2,num=4})

    table.insert(self.itemList,{id=5,num=1})
    table.insert(self.itemList,{id=6,num=8})

    table.insert(self.GemList,{id=3,num=1})
    table.insert(self.GemList,{id=4,num=4})
end

PlayerData:Init()--调用初始化方法

--print(PlayerData.equipList[1].id..PlayerData.equipList[1].num)