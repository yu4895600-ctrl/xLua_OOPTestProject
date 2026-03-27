--先通过AB管理器加载JSON文件
local txt=AssetBundleManager:LoadResource("json","ItemData",typeof(TextAsset))
--解析JSON文件
local itemList=Json.decode(txt.text)

--itemList[0]表示的是json文件中当前行
--构建新表进行转存
--通过ItemList[].Id作为键，把ItemList[]作为值
ItemData={}
for _,value in pairs(itemList) do
    ItemData[value.id]=value
end

for k,v in pairs(ItemData) do
    print(k,v)
end