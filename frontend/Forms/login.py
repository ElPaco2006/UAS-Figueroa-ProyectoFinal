import PySimpleGUI as sg
from form_manager import Form, change_form, form_loop
from api import APIRequest
import sys


class LoginForm(Form):
    def __init__(self):
        super().__init__()
        self.window = sg.Window("Login", self.__build_layout())

    def handle_event(self, event, values):
        match event:
            case 'Iniciar Sesión':
                self.__logIn(values['-USERNAME-'], values['-PASSWORD-'])
            case 'Salir':
                sys.exit()

    def __logIn(self, username, password):
        status_code, user = (
            APIRequest('login', 'GET')
            .add_param('username', username)
            .add_param('password', password)
            .call()
        )

        if status_code == 200:
            from Forms.main import MainForm
            change_form(MainForm(user['username']))

    def __build_layout(self):
        layout = [
            [sg.Text('Nombre de Usuario')],
            [sg.InputText(key='-USERNAME-')],
            [sg.Text('Contraseña')],
            [sg.InputText(key='-PASSWORD-', password_char='*')],
            [sg.Button('Iniciar Sesión'), sg.Button('Salir')]
        ]

        return layout


if __name__ == '__main__':
    change_form(LoginForm())
    form_loop()
