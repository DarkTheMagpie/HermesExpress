
using System.Net;

namespace HermesExpress.Services
{
    public static class EmailTemplates
    {
        public static string ResetPassword(string resetLink)
        {
            string safeLink = WebUtility.HtmlEncode(resetLink);

            return $"""
                <div style="
                    background:#F4F1E5;
                    padding:30px;
                    font-family:Georgia,serif;">

                    <div style="
                        max-width:550px;
                        margin:auto;
                        background:#FCFAF2;
                        border:1px solid #D9D2BD;
                        border-radius:20px;
                        padding:35px;">

                        <p style="
                            color:#84964B;
                            letter-spacing:3px;">
                            A MESSAGE FROM HERMES
                        </p>

                        <h1 style="color:#355C2D;">
                            HermesExpress 🪽
                        </h1>

                        <h2 style="color:#355C2D;">
                            Забыли пароль?
                        </h2>

                        <p style="color:#756F5D;">
                            Даже боги иногда что-то забывают!
                        </p>

                        <p style="color:#756F5D;">
                            Мы получили запрос на восстановление
                            пароля вашего аккаунта.
                        </p>

                        <a href="{safeLink}" style="
                            display:inline-block;
                            background:#F45A0B;
                            color:white;
                            padding:16px 25px;
                            border-radius:12px;
                            text-decoration:none;">
                            Восстановить пароль
                        </a>

                        <p style="
                            color:#756F5D;
                            margin-top:25px;">
                            Если вы не запрашивали восстановление
                            пароля, просто проигнорируйте письмо.
                        </p>

                        <hr style="border:1px solid #E7E8D5;">

                        <p style="
                            color:#84964B;
                            text-align:center;">
                            🌿 Made with love & a little magic 🍊
                        </p>

                    </div>

                </div>
                """;
        }
    }
}
