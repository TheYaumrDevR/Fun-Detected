using System;
using System.Collections.Generic;

using UnityEngine;
using UnityEngine.UIElements;

using Org.Ethasia.Fundetected.Ioadapters.Technical;

namespace Org.Ethasia.Fundetected.Technical.UIToolkit
{
    [UxmlElement]
    public partial class ConfirmationDialog : FunDetectedWindowExtension
    {
        private const string TEXT_LABEL_NAME = "confirmation-dialog-text";
        private const string NO_BUTTON_NAME = "confirmation-dialog-no-button";
        private const string YES_BUTTON_NAME = "confirmation-dialog-yes-button";

        private Label textLabel;
        private Button noButton;
        private Button yesButton;
        private Action onConfirm;

        public event Action Closed;

        public void Open(string titleKey, string textKey, Action confirmCallback)
        {
            if (IsOpen)
            {
                return;
            }

            var localizationGateway = TechnicalFactory.GetInstance().CreateLocalizationGateway();

            BaseWindow.TitleKey = titleKey;
            textLabel.text = localizationGateway.GetLocalizedString(textKey);
            onConfirm = confirmCallback;

            IsOpen = true;
        }

        public void Close()
        {
            if (!IsOpen)
            {
                return;
            }

            IsOpen = false;
            onConfirm = null;

            Closed?.Invoke();
        }

        protected override string GetBaseWindowName()
        {
            return "base-window";
        }

        protected override void Initialize()
        {
            var visualTree = Resources.Load<VisualTreeAsset>("UIElements/ConfirmationDialog");
            visualTree.CloneTree(this);

            textLabel = this.Q<Label>(TEXT_LABEL_NAME);
            noButton = this.Q<Button>(NO_BUTTON_NAME);
            yesButton = this.Q<Button>(YES_BUTTON_NAME);

            noButton.RegisterCallback<ClickEvent>(OnNoClick);
            yesButton.RegisterCallback<ClickEvent>(OnYesClick);
        }

        protected override List<VisualElement> FindChildrenToMoveToContentArea()
        {
            var result = new List<VisualElement>();

            if (BaseWindow != null)
            {
                foreach (var child in BaseWindow.Children())
                {
                    if (child.name.StartsWith("confirmation-dialog"))
                    {
                        result.Add(child);
                    }
                }
            }

            return result;
        }

        private void OnNoClick(ClickEvent clickEvent)
        {
            Close();
        }

        private void OnYesClick(ClickEvent clickEvent)
        {
            Action callback = onConfirm;

            Close();
            callback?.Invoke();
        }
    }
}