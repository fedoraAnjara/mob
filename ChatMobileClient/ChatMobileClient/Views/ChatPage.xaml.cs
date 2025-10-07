using ChatMobileClient.Services;
using Microsoft.Maui.Controls;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;

namespace ChatMobileClient.Views
{
    public partial class ChatPage : ContentPage
    {
        private readonly ApiService _api;
        private readonly User _user;
        public ObservableCollection<MessageViewModel> Messages { get; set; }
        private bool _refreshing;

        public ChatPage(User user)
        {
            InitializeComponent();
            _user = user;
            _api = new ApiService();
            Messages = new ObservableCollection<MessageViewModel>();
            MessagesView.ItemsSource = Messages;

            _refreshing = true;
            StartAutoRefresh();
        }

        private async void SendButton_Clicked(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(MessageEntry.Text)) return;

            await _api.SendMessage(_user.UserId, MessageEntry.Text);
            MessageEntry.Text = "";
            await RefreshMessages();
        }

        private async void StartAutoRefresh()
        {
            var previousCount = 0;
            while (_refreshing)
            {
                var msgs = await _api.GetMessages();
                if (msgs.Length != previousCount) // Rafraîchir seulement si changement
                {
                    Messages.Clear();
                    foreach (var m in msgs.Select(x => new MessageViewModel
                    {
                        MessageId = x.MessageId,
                        User = x.User,
                        Content = x.Content,
                        CreatedAt = x.CreatedAt,
                        IsMine = x.User == _user.Username
                    }))
                    {
                        Messages.Add(m);
                    }

                    previousCount = msgs.Length;

                    if (Messages.Count > 0)
                        MessagesView.ScrollTo(Messages.Last(), position: ScrollToPosition.End, animate: true);
                }

                await Task.Delay(3000);
            }
        }


        private async Task RefreshMessages()
        {
            var msgs = await _api.GetMessages();
            Messages.Clear();
            foreach (var m in msgs.Select(x => new MessageViewModel
            {
                MessageId = x.MessageId,
                User = x.User,
                Content = x.Content,
                CreatedAt = x.CreatedAt,
                IsMine = x.User == _user.Username
            }))
            {
                Messages.Add(m);
            }

            
            if (Messages.Count > 0)
            {
                MessagesView.ScrollTo(Messages.Last(), position: ScrollToPosition.End, animate: true);
            }
        }
    }

    public class MessageViewModel
    {
        public int MessageId { get; set; }
        public string User { get; set; }
        public string Content { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsMine { get; set; }
    }
}
