import PySimpleGUI as sg
from form_manager import Form, change_form, form_loop
from api import APIRequest


class UserForm(Form):
    def __init__(self, username):
        super().__init__()
        self.username = username
        self.user_data = {}
        self.__get_user_info()

        self.window = sg.Window(username, self.__build_layout())

    def handle_event(self, event, values):
        match event:
            case 'Modificar':
                change_form(UserEditForm(self.user_data))
            case 'Eliminar':
                status_code, _ = APIRequest(f'user/{self.username}', 'DELETE').call()
                if status_code == 204:
                    sg.popup_ok('Usuario eliminado con exito.')
                    from Forms.login import LoginForm
                    change_form(LoginForm())
            case 'Regresar':
                from Forms.main import MainForm
                change_form(MainForm(self.username))

    def __build_layout(self):
        FIELD_SIZE = 30
        layout = [
            [sg.Text(f'Bienvenido "{self.username}"', font=("Arial", 32))],
            [sg.Push(), sg.Text('Nombre de Usuario:'), sg.Text(self.user_data.get('username', ' '), size=FIELD_SIZE)],
            [sg.Push(), sg.Text('Correo:'), sg.Text(self.user_data.get('email', ' '), size=FIELD_SIZE)],
            [sg.Push(), sg.Text('Nombre(s):'), sg.Text(self.user_data.get('firstName', ' '), size=FIELD_SIZE)],
            [sg.Push(), sg.Text('Apellidos(s):'), sg.Text(self.user_data.get('lastName', ' '), size=FIELD_SIZE)],
            [sg.Button('Modificar'), sg.Button('Eliminar')],
            [sg.Button('Regresar')]
        ]

        return layout

    def __get_user_info(self):
        status_code, data = APIRequest(f'user/{self.username}', 'GET').call()
        if status_code == 200:
            self.user_data = data


class UserEditForm(Form):
    def __init__(self, data):
        super().__init__()
        self.data = data
        self.window = sg.Window(data.get('username'), self.__build_layout())

    def handle_event(self, event, values):
        match event:
            case 'Confirmar cambios':
                username = values['-USERNAME-']
                password = values['-PASSWORD-']
                confirm_password = values['-CONFIRM-PASSWORD-']
                email = values['-EMAIL-']
                first_name = values['-FIRSTNAME-']
                last_name = values['-LASTNAME-']

                if password != confirm_password:
                    sg.popup_error('Las contraseñas no coinciden')
                    return

                if not username: username = '__keep__'
                if not password: password = '__keep__'
                if not email: email = '__keep__'
                if not first_name: first_name = '__keep__'
                if not last_name: last_name = '__keep__'

                status_code, result = (
                    APIRequest(f'user/{self.data['username']}', 'PATCH')
                    .add_param('username', username)
                    .add_param('password', password)
                    .add_param('firstname', first_name)
                    .add_param('lastname', last_name)
                    .add_param('email', email)
                    .call()
                )

                if status_code == 200:
                    sg.popup_ok('Usuario modificado con exito.')
                    change_form(UserForm(result['username']))

            case 'Regresar':
                change_form(UserForm(self.data.get('username')))

    def __build_layout(self):
        FIELD_SIZE = 30
        FOO = 18
        layout = [
            [
                sg.Text('Nombre de Usuario:', justification='right', size=FOO),
                sg.InputText(self.data.get('username', ''), key='-USERNAME-', size=FIELD_SIZE)
            ],
            [
                sg.Text('Contraseña:', justification='right', size=FOO),
                sg.InputText(key='-PASSWORD-', size=FIELD_SIZE // 2, password_char='*'),
                sg.Text('Confirmar contraseña:'),
                sg.InputText(key='-CONFIRM-PASSWORD-', size=FIELD_SIZE // 2, password_char='*')
            ],
            [
                sg.Text('Correo:', justification='right', size=FOO),
                sg.InputText(self.data.get('email', ''), key='-EMAIL-', size=FIELD_SIZE)
            ],
            [
                sg.Text('Nombre(s):', justification='right', size=FOO),
                sg.InputText(self.data.get('firstName', ''), key='-FIRSTNAME-', size=FIELD_SIZE)
            ],
            [
                sg.Text('Apellidos(s):', justification='right', size=FOO),
                sg.InputText(self.data.get('lastName', ''), key='-LASTNAME-', size=FIELD_SIZE)
            ],
            [sg.Button('Confirmar cambios')],
            [sg.Button('Regresar')]
        ]

        return layout


if __name__ == '__main__':
    change_form(UserForm('ElPaco2006'))
    form_loop()
