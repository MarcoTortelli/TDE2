namespace MathGame
{
    public partial class MainPage : ContentPage
    {
        int iLB1 = 0;
        int iLB2 = 0;
        int iLB3 = 0;

        double fR = 0;

        int iAcertouCont = 0;
        int iErrouCont = 0;
        int pontos = 0;

        int questaoAtual = 0;
        const int totalQuestoes = 10;

        int dificuldade = 1;

        int tempoRestante = 30;

        IDispatcherTimer timer;

        Random rand = new Random();

        public MainPage()
        {
            InitializeComponent();

            pkDificuldade.SelectedIndex = 0;

            timer = Dispatcher.CreateTimer();
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += Timer_Tick;

            IniciarJogo();
        }

        private void IniciarJogo()
        {
            iAcertouCont = 0;
            iErrouCont = 0;
            pontos = 0;
            questaoAtual = 0;

            lbAcertou.Text = "Acertos: 0";
            lbErrou.Text = "Erros: 0";
            lbPontos.Text = "Pontos: 0";

            layoutFinal.IsVisible = false;

            btOK.IsEnabled = true;
            txR.IsEnabled = true;

            progressQuestao.Progress = 0;

            GerarJogo();
        }

        private void pkDificuldade_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            if (pkDificuldade.SelectedIndex == -1)
                return;

            dificuldade = pkDificuldade.SelectedIndex + 1;

            if (questaoAtual > 0)
            {
                timer.Stop();
                IniciarJogo();
            }
        }

        private void GerarJogo()
        {
            questaoAtual++;

            int maxNumero;

            switch (dificuldade)
            {
                case 1:
                    maxNumero = 10;
                    break;

                case 2:
                    maxNumero = 50;
                    break;

                case 3:
                    maxNumero = 100;
                    break;

                default:
                    maxNumero = 10;
                    break;
            }

            iLB1 = rand.Next(1, maxNumero + 1);
            iLB3 = rand.Next(1, maxNumero + 1);

            iLB2 = rand.Next(1, 5);

            if (iLB2 == 2 && iLB3 > iLB1)
            {
                int temp = iLB1;
                iLB1 = iLB3;
                iLB3 = temp;
            }

            if (iLB2 == 4)
            {
                iLB3 = rand.Next(1, maxNumero + 1);

                int resultado = rand.Next(1, maxNumero + 1);

                iLB1 = iLB3 * resultado;
            }

            switch (iLB2)
            {
                case 1:
                    fR = iLB1 + iLB3;
                    lb2.Text = "+";
                    break;

                case 2:
                    fR = iLB1 - iLB3;
                    lb2.Text = "-";
                    break;

                case 3:
                    fR = iLB1 * iLB3;
                    lb2.Text = "×";
                    break;

                case 4:
                    fR = (double)iLB1 / iLB3;
                    lb2.Text = "÷";
                    break;
            }

            lb1.Text = iLB1.ToString();
            lb3.Text = iLB3.ToString();

            lbProgresso.Text =
                $"Questão {questaoAtual} de {totalQuestoes}";

            progressQuestao.Progress =
                (double)questaoAtual / totalQuestoes;

            txR.Text = "";
            txR.Focus();

            imR.Source = "question.png";
            lbFeedback.Text = "";

            tempoRestante = 30;

            AtualizarTimerVisual();

            timer.Start();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            tempoRestante--;

            AtualizarTimerVisual();

            if (tempoRestante <= 0)
            {
                timer.Stop();

                iErrouCont++;

                lbErrou.Text =
                    $"Erros: {iErrouCont}";

                imR.Source = "loose.png";

                lbFeedback.Text =
                    $"Tempo esgotado! Resposta: {fR}";

                lbFeedback.TextColor = Colors.Red;

                btOK.IsEnabled = false;
                txR.IsEnabled = false;

                MainThread.BeginInvokeOnMainThread(
                    async () =>
                    {
                        await Task.Delay(1500);

                        btOK.IsEnabled = true;
                        txR.IsEnabled = true;

                        if (questaoAtual < totalQuestoes)
                        {
                            GerarJogo();
                        }
                        else
                        {
                            FinalizarJogo();
                        }
                    });
            }
        }

        private void AtualizarTimerVisual()
        {
            lbTimer.Text =
                $"Tempo: {tempoRestante}s";

            progressTimer.Progress =
                (double)tempoRestante / 30;

            if (tempoRestante <= 3)
            {
                lbTimer.TextColor = Colors.Red;
                progressTimer.ProgressColor = Colors.Red;
            }
            else if (tempoRestante <= 5)
            {
                lbTimer.TextColor = Colors.Orange;
                progressTimer.ProgressColor = Colors.Orange;
            }
            else
            {
                lbTimer.TextColor = Colors.Green;
                progressTimer.ProgressColor = Colors.Green;
            }
        }

        private async void btOK_Clicked(
            object sender,
            EventArgs e)
        {
            if (tempoRestante <= 0)
                return;

            if (string.IsNullOrWhiteSpace(txR.Text))
            {
                await DisplayAlertAsync(
                    "ERRO",
                    "Digite uma resposta.",
                    "OK");

                return;
            }

            if (!double.TryParse(
                txR.Text,
                out double resultadoUsuario))
            {
                await DisplayAlertAsync(
                    "ERRO",
                    "Digite apenas números.",
                    "OK");

                return;
            }

            timer.Stop();
            btOK.IsEnabled = false;
            txR.IsEnabled = false;

            if (Math.Abs(resultadoUsuario - fR) < 0.001)
            {
                iAcertouCont++;

                int pontosBase = CalcularPontosBase();

                int bonusVelocidade = tempoRestante;

                int pontosQuestao =
                    pontosBase + bonusVelocidade;

                pontos += pontosQuestao;

                lbAcertou.Text =
                    $"Acertos: {iAcertouCont}";

                lbPontos.Text =
                    $"Pontos: {pontos}";

                imR.Source = "win.png";

                lbFeedback.Text =
                    $"Correto! +{pontosQuestao} pontos";

                lbFeedback.TextColor = Colors.Green;
            }
            else
            {
                iErrouCont++;

                lbErrou.Text =
                    $"Erros: {iErrouCont}";

                imR.Source = "loose.png";

                lbFeedback.Text =
                    $"Incorreto! Resposta correta: {fR}";

                lbFeedback.TextColor = Colors.Red;
            }

            await Task.Delay(1500);

            btOK.IsEnabled = true;
            txR.IsEnabled = true;

            if (questaoAtual < totalQuestoes)
            {
                GerarJogo();
            }
            else
            {
                FinalizarJogo();
            }
        }

        private int CalcularPontosBase()
        {
            switch (dificuldade)
            {
                case 1:
                    return 10;

                case 2:
                    return 20;

                case 3:
                    return 30;

                default:
                    return 10;
            }
        }

        private void FinalizarJogo()
        {
            timer.Stop();

            btOK.IsEnabled = false;
            txR.IsEnabled = false;

            double aproveitamento =
                (double)iAcertouCont / totalQuestoes * 100;

            string classificacao;

            if (aproveitamento >= 90)
            {
                classificacao = "EXCELENTE!";
            }
            else if (aproveitamento >= 70)
            {
                classificacao = "MUITO BOM!";
            }
            else if (aproveitamento >= 50)
            {
                classificacao = "BOM!";
            }
            else if (aproveitamento >= 30)
            {
                classificacao = "PODE MELHORAR!";
            }
            else
            {
                classificacao = "CONTINUE PRATICANDO!";
            }

            lbResultadoFinal.Text =
                $"Pontuação: {pontos}\n" +
                $"Acertos: {iAcertouCont}\n" +
                $"Erros: {iErrouCont}\n" +
                $"Aproveitamento: {aproveitamento:F0}%\n\n" +
                $"{classificacao}";

            layoutFinal.IsVisible = true;
        }

        private void btNovoJogo_Clicked(
            object sender,
            EventArgs e)
        {
            IniciarJogo();
        }
    }
}
