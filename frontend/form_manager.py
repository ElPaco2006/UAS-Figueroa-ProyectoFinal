import PySimpleGUI as sg

sg.theme('DarkGrey13')


class Form:
    def __init__(self):
        self.window = sg.Window("Empty Form")

    def handle_event(self, event, values):
        pass


current_form: Form = Form()


def form_loop():
    while True:
        event, values = current_form.window.read()
        if event == sg.WIN_CLOSED:
            break
        current_form.handle_event(event, values)

    current_form.window.close()


def change_form(form: Form):
    global current_form
    current_form.window.close()
    current_form = form
