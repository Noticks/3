using System;
using System.Threading;
using System.Windows;
using System.Windows.Threading;

namespace ThreadPriorityDemo
{
    public partial class MainWindow : Window
    {
        private Thread highPriorityThread;
        private volatile bool isHighPriorityRunning = false;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void btnProgress_Click(object sender, RoutedEventArgs e)
        {
            btnProgress.IsEnabled = false;
            txtProgress.Text = "Запуск потока с прогресс-баром...";
            progressBar.Value = 0;

            Thread progressThread = new Thread(() =>
            {
                try
                {
                    for (int i = 0; i <= 100; i++)
                    {
                        Dispatcher.BeginInvoke(new Action(() =>
                        {
                            progressBar.Value = i;
                            txtProgress.Text = $"Выполнение: {i}%";
                        }));

                        Thread.Sleep(50);

                        if (i % 10 == 0)
                        {
                            Dispatcher.BeginInvoke(new Action(() =>
                            {
                                AddLog($"Прогресс: {i}% (Поток: {Thread.CurrentThread.ManagedThreadId}, Приоритет: {Thread.CurrentThread.Priority})");
                            }));
                        }
                    }

                    Dispatcher.BeginInvoke(new Action(() =>
                    {
                        txtProgress.Text = "Завершено!";
                        btnProgress.IsEnabled = true;
                        AddLog("✓ Поток с прогресс-баром завершил работу");
                    }));
                }
                catch (Exception ex)
                {
                    Dispatcher.BeginInvoke(new Action(() =>
                    {
                        AddLog($"Ошибка в потоке прогресса: {ex.Message}");
                        btnProgress.IsEnabled = true;
                    }));
                }
            });

            progressThread.IsBackground = true;
            progressThread.Priority = ThreadPriority.Normal;
            progressThread.Start();
        }

        private void btnHighPriority_Click(object sender, RoutedEventArgs e)
        {
            if (isHighPriorityRunning)
            {
                AddLog("Поток уже выполняется!");
                return;
            }

            isHighPriorityRunning = true;
            btnHighPriority.IsEnabled = false;
            txtPriority.Text = "Запуск потока с высоким приоритетом...";

            highPriorityThread = new Thread(() =>
            {
                try
                {
                    int calculationCount = 0;
                    DateTime startTime = DateTime.Now;

                    Dispatcher.BeginInvoke(new Action(() =>
                    {
                        AddLog($"Фаза 1: Приоритет Normal (Поток: {highPriorityThread.ManagedThreadId})");
                    }));

                    Thread.Sleep(1000); 

                    highPriorityThread.Priority = ThreadPriority.Highest;
                    Dispatcher.BeginInvoke(new Action(() =>
                    {
                        AddLog($"Фаза 2: Приоритет повышен до Highest");
                    }));

                    for (int i = 0; i < 10000000; i++)
                    {
                        calculationCount++;
                        if (i % 1000000 == 0)
                        {
                            Dispatcher.BeginInvoke(new Action(() =>
                            {
                                txtPriority.Text = $"Вычисления: {i / 100000}%";
                            }));
                        }
                    }

                    highPriorityThread.Priority = ThreadPriority.Normal;
                    Dispatcher.BeginInvoke(new Action(() =>
                    {
                        AddLog($"Фаза 3: Приоритет возвращен к Normal");
                    }));

                    Thread.Sleep(500);

                    TimeSpan duration = DateTime.Now - startTime;

                    Dispatcher.BeginInvoke(new Action(() =>
                    {
                        txtPriority.Text = $"Завершено! Выполнено вычислений: {calculationCount:N0}";
                        AddLog($"✓ Поток с изменением приоритета завершен за {duration.TotalSeconds:F2} сек");
                        btnHighPriority.IsEnabled = true;
                        isHighPriorityRunning = false;
                    }));
                }
                catch (Exception ex)
                {
                    Dispatcher.BeginInvoke(new Action(() =>
                    {
                        AddLog($"Ошибка в высокоприоритетном потоке: {ex.Message}");
                        btnHighPriority.IsEnabled = true;
                        isHighPriorityRunning = false;
                    }));
                }
            });

            highPriorityThread.IsBackground = true;
            highPriorityThread.Start();
        }

        private void btnNoDispatcher_Click(object sender, RoutedEventArgs e)
        {
            txtNoDispatcher.Text = "Запуск потока БЕЗ использования Dispatcher...";

            Thread faultyThread = new Thread(() =>
            {
                try
                {
                    for (int i = 1; i <= 5; i++)
                    {
                        txtNoDispatcher.Text = $"Попытка обновления #{i} без Dispatcher";
                        Thread.Sleep(500);
                    }
                }
                catch (Exception ex)
                {
                    Dispatcher.BeginInvoke(new Action(() =>
                    {
                        txtNoDispatcher.Text = $"ОШИБКА: {ex.GetType().Name} - {ex.Message}";
                        AddLog($"✗ Исключение при обновлении UI без Dispatcher: {ex.Message}");
                        AddLog("✓ Правильно: использовать Dispatcher.BeginInvoke() для обновления UI");
                    }));
                }
            });

            faultyThread.IsBackground = true;
            faultyThread.Start();
        }

        private void AddLog(string message)
        {
            txtLog.Text += $"{DateTime.Now:HH:mm:ss} - {message}\n";
            txtLog.ScrollToEnd();
        }

        protected override void OnClosed(EventArgs e)
        {
            isHighPriorityRunning = false;
            base.OnClosed(e);
        }
    }
}
