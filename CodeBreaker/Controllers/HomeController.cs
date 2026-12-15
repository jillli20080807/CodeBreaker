using Microsoft.AspNetCore.Mvc;

namespace CodeBreaker.Controllers
{
    public class HomeController : Controller
    {
        // 儲存五個關卡的正確答案
        string[] Words = { "CAT", "DOG", "APPLE", "MOON", "SECRET" };

        // 儲存每一關的密碼位移量
        int[] Keys = { 1, 2, 3, 4, 5 };

        // 記錄目前關卡，陣列從 0 開始
        static int Level = 0;

        // 記錄玩家目前的積分
        static int Score = 0;

        // 凱撒密碼加密方法（講義 MR9）
        public string Encrypt(string OldText, int k)
        {
            // 將文字轉成大寫
            OldText = OldText.ToUpper();

            // 將字串轉成字元陣列
            char[] X = OldText.ToCharArray();

            // 逐一處理每個字元
            for (int i = 0; i < X.Length; i++)
            {
                // 將字元轉成 ASCII 數字
                int Num = (int)X[i];

                // 加上位移量
                Num = Num + k;

                // 超過 Z 時，從 A 重新開始
                if (Num > 90)
                {
                    Num = (Num - 90) + 64;
                }

                // 將數字轉回字元
                X[i] = (char)Num;
            }

            // 將字元陣列組合成字串
            return new string(X);
        }

        // 將目前的遊戲資料傳給前端
        private void ShowGame()
        {
            // 傳送目前積分
            ViewBag.Score = Score;

            // 判斷是否完成全部關卡
            ViewBag.Finish = Level >= Words.Length;

            // 尚未通關時才產生題目
            if (Level < Words.Length)
            {
                ViewBag.Level = Level + 1;
                ViewBag.Key = Keys[Level];

                // 呼叫加密方法產生目前關卡的密碼
                ViewBag.Code = Encrypt(Words[Level], Keys[Level]);
            }
        }
        // 顯示遊戲介紹首頁
        public IActionResult Start()
        {
            return View();
        }
        // 進入遊戲首頁
        public IActionResult Index()
        {
            ViewBag.Msg = "請破解密碼！";

            ShowGame();

            return View();
        }

        // 接收玩家提交的答案（講義 MR5）
        [HttpPost]
        public IActionResult Index(string Answer)
        {
            // 確認遊戲尚未結束
            if (Level < Words.Length)
            {
                // 判斷答案，忽略大小寫與前後空格
                if (Answer != null &&
                    Answer.Trim().ToUpper() == Words[Level])
                {
                    // 答對加 10 分
                    Score = Score + 10;

                    // 進入下一關
                    Level++;

                    ViewBag.Msg = "答對了！獲得 10 分！";
                }
                else
                {
                    // 答錯時留在原本關卡
                    ViewBag.Msg = "答案錯誤，請再試一次！";
                }
            }

            // 更新前端遊戲資料
            ShowGame();

            return View();
        }

        // 重新開始遊戲
        public IActionResult Restart()
        {
            // 將關卡與積分歸零
            Level = 0;
            Score = 0;

            // 重新導向遊戲首頁（講義 MR8）
            return RedirectToAction("Index");
        }
        // 返回遊戲介紹首頁
        public IActionResult Back()
        {
            return RedirectToAction("Start");
        }
    }
}
