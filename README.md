遊戲難度設置:前段為靜止的雲朵，到了中段會出現會移動的雲朵，最後在終點前有雲朵設定為被踩到會消失(影片中沒示範到)
1.	螢幕截圖            
2.	GitHub連結
https://github.com/hsuanlee03/1151VR-HW8-414262569-chlee/tree/main
3.	YouTube連結
https://youtube.com/shorts/G34vLLZgcUY
4.	說明製作流程和相關操作
<GitHub>
1.開啟新的repository並命名
2.在Settings中設定共享
3.將專案儲存進去
<專案開啟>
1.開啟Unity
2.建立2D專案
<基礎環境與背景> 
1.匯入素材：將 2D 圖片（cat、cat_walk1~3、cat_jump、cloud、flag、background、background_clear）拖入 Assets
2.設置背景：將 background 拖入場景，調整 Position 和 Scale，並將 Order in Layer 設為 -1
3.調整相機：撰寫腳本（CameraController），掛載到 Main Camera 上，設定上下高度邊界限制並跟隨玩家移動
<Player> 
1.將 cat 拖入場景，設定 Position 和 Scale
2.加上 Circle Collider 2D 與 Box Collider 2D，調整大小貼合貓咪腳部與身體
3.加上 Rigidbody 2D，調整 Gravity Scale 為 3，並勾選 Freeze Rotation 的 Z
4.製作動畫：在 Animation 視窗建立 Walk 與 Jump 動畫，並於 Animator 視窗設定 JumpTrigger 參數與雙向狀態轉換連線
5.撰寫腳本（PlayerController），掛載到 cat 上
<雲朵平台（cloud）與中段機關設計>
1.將 cloud 放到 Hierarchy，調整 Position 和 Scale
2.加上 Rigidbody 2D，將 Body Type 設為 Kinematic
3加上 Box Collider 2D，調整大小貼合雲朵
4.製作成 Prefab，將設定好的 cloud 從 Hierarchy 拖回 Project（視窗變成藍色的 Prefab）
5.關卡與中段挑戰配置：從 Prefab 拖拉多朵雲由下往上排列，初段保持固定不動；撰寫腳本（MovingCloud）掛載於中後段雲朵上，設定 Horizontal（左右移動）、Vertical（上下浮動）與 Disappearing（踩踏後短暫消失並重生）以增加關卡難度
<終點旗（flag）>
1.將 flag 放到 Hierarchy 中最頂端雲朵上方，調整 Position 和 Scale
2.加上 Box Collider 2D，調整大小並勾選 Is Trigger
<過關畫面（ClearScene）與場景登錄>
1.新增場景並儲存為 ClearScene，將 background_clear 拖入場景中央並調整 Scale
2.在 Hierarchy 新增空物件，命名為 ClearDirector，撰寫腳本（ClearDirector）並掛載上去，設定點擊畫面回到 GameScene
3.開啟 File -> Build Profiles（Scene List），將 GameScene 與 ClearScene 依序加入場景列表中
