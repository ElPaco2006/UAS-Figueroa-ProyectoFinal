import form_manager
from Forms.login import LoginForm


def main():
    form_manager.change_form(LoginForm())
    form_manager.form_loop()


if __name__ == '__main__':
    main()
