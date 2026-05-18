# 卡牌配對遊戲 (Card Match Game)

## 專案簡介
這是一款使用 C# 與 Windows Forms 開發的經典「記憶翻牌」小遊戲，玩家需要在最短的時間與最少的翻牌次數內，將畫面上所有相同圖案的撲克牌配對成功。遊戲內建動態難度調整、完善的防呆機制以及豐富的視覺與聽覺回饋，提供流暢的遊玩體驗。

## 執行說明
- **三種難度自由切換**：透過左上角可選取遊戲難度，包含 Easy (4x4)、Medium (4x6)、Hard (6x6)，視窗與盤面會自動精準縮放與置中。
- **完善的計分系統**：遊戲上方即時紀錄並顯示玩家的「消耗時間」與「翻牌次數」。
- **視覺與聽覺雙重回饋**：
  - 配對成功：外框亮綠燈、進度條實時增加、播放成功音效。
  - 配對失敗：外框亮紅燈、鎖定畫面 0.8 秒後自動蓋牌、播放失敗音效。
- **防止意外關閉**：攔截視窗關閉事件，跳出確認視窗，避免玩家誤觸流失進度。若要重新開始左上角也有 Restart 選項可以按。

## 截圖畫面
<img width="447" height="701" alt="image" src="https://github.com/user-attachments/assets/54a0a4ab-5b3f-4c2d-b089-947054938cdc" />
<img width="446" height="702" alt="image" src="https://github.com/user-attachments/assets/d0fda16c-7046-4b2b-814b-8931b23cc128" />
<img width="577" height="962" alt="image" src="https://github.com/user-attachments/assets/93a7c030-8b61-4106-920e-e22d27dc8e6b" />
