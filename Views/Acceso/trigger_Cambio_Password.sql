USE [ALDENWEB]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- Elimina el trigger si ya existe
IF OBJECT_ID('dbo.trg_Cambio_Password', 'TR') IS NOT NULL
    DROP TRIGGER dbo.trg_Cambio_Password;
GO

CREATE TRIGGER [dbo].[trg_Cambio_Password]
ON [dbo].[USUARIOS3]
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @Token VARCHAR(15);
    DECLARE @Correo NVARCHAR(255);

    -- Obtener los valores actualizados en la columna Token
    SELECT 
        @Token = i.Token,
        @Correo = i.Correo
    FROM INSERTED i
    INNER JOIN DELETED d ON i.Correo = d.Correo
    WHERE i.Token <> d.Token;  -- Solo si el Token fue actualizado

    -- Verificar que hay datos para enviar el correo
    IF @Token IS NOT NULL AND @Correo IS NOT NULL
    BEGIN
        DECLARE @Body NVARCHAR(MAX);

        SET @Body = 
        N'<html>
        <head>
            <style>
                body {
                    font-family: Arial, sans-serif;
                    background-color: #f9f9f9;
                    color: #333;
                    line-height: 1.6;
                    margin: 0;
                    padding: 20px;
                }
                .email-container {
                    max-width: 600px;
                    margin: auto;
                    background: #ffffff;
                    padding: 20px;
                    border-radius: 8px;
                    box-shadow: 0 2px 4px rgba(0, 0, 0, 0.1);
                }
                .header {
                    background-color: #2E86C1;
                    color: white;
                    padding: 10px 20px;
                    border-radius: 8px 8px 0 0;
                    text-align: center;
                    font-size: 20px;
                    font-weight: bold;
                    display: flex;
                    align-items: center;
                    justify-content: center;
                }
                .header img {
                    width: 40px;
                    height: 40px;
                    margin-right: 10px;
                    filter: invert(100%) brightness(100%); /* Hace que el icono se vea blanco */
                }
                .content {
                    padding: 20px;
                    text-align: center;
                }
                .token-box {
                    font-size: 22px;
                    font-weight: bold;
                    color: #2E86C1;
                    background: #f2f2f2;
                    padding: 10px;
                    display: inline-block;
                    border-radius: 5px;
                    margin: 10px auto;
                }
                .footer {
                    margin-top: 20px;
                    text-align: center;
                    font-size: 12px;
                    color: #888;
                }
            </style>
        </head>
        <body>
            <div class="email-container">
                <div class="header">
                    <img src="https://web.alden.mx/Imagenes/AldenIcono.png" alt="Alden Logo">
                    Restablecimiento de Contraseña
                </div>
                <div class="content">
                    <p>Estimado usuario,</p>
                    <p>Se ha generado un código de restablecimiento de contraseña para su cuenta. Utilice el siguiente código para continuar con el proceso:</p>
                    <div class="token-box">' + @Token + N'</div>
					<p>Despues de haber ingresado tu codigo en el portal, tu contraseña se reestablecera<br>con una generica "1234"</p>
                    <p>Si no ha solicitado un cambio de contraseña, por favor ignore este correo.</p>
                </div>
                <div class="footer">
                    Si necesita ayuda, por favor contacte al equipo de soporte técnico.
                </div>
            </div>
        </body>
        </html>';

        -- Enviar el correo
        EXEC msdb.dbo.sp_send_dbmail
            @profile_name = 'ALDEN',
            @recipients = @Correo,
            @subject = 'Restablecimiento de Contraseña',
            @body = @Body,
            @body_format = 'HTML';
    END;
END;
GO
