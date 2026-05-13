namespace JogoDaCobrinha
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        /// [STAThread] -> necessário para componentes gráficos
        /// para o Windows Forms funcionar corretamente
        [STAThread]
        static void Main()
        {
            // Ativa o visual moderno do Windows
            // Sem isso, os botões e componentes ficam com aparência antiga
            Application.EnableVisualStyles();

            // Configuração para compatibilidade de renderização (renderizar -> mostrar na tela) de teste
            // false -> Usa o mecanismo mais moderno
            Application.SetCompatibleTextRenderingDefault(false);
        }
    }
}