import PySimpleGUI as sg
from form_manager import Form, change_form
from api import APIRequest

sg.theme('DarkGrey13')

class LoginForm(Form):
    def __init__(self):
        super().__init__()
        self.window = sg.Window("Login", self.__build_layout())

    def handle_event(self, event, values):
        if event == 'Submit':
            status_code, user = (
                APIRequest('login', 'GET')
                .add_param('username', values['-USERNAME-'])
                .add_param('password', values['-PASSWORD-'])
                .call()
            )

            if status_code == 200:
                pass
        else:
            print('User cancelled')

    def __build_layout(self):
        layout = [
            [sg.Text('Nombre de Usuario')],
            [sg.InputText(key='-USERNAME-')],
            [sg.Text('Contraseña')],
            [sg.InputText(key='-PASSWORD-', password_char='*')],
            [sg.Button('Submit'), sg.Button('Cancel')]
        ]

        return layout
