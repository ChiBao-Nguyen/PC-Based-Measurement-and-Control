/* USER CODE BEGIN Header */
/**
  ******************************************************************************
  * @file           : main.c
  * @brief          : Main program body
  ******************************************************************************
  * @attention
  *
  * Copyright (c) 2025 STMicroelectronics.
  * All rights reserved.
  *
  * This software is licensed under terms that can be found in the LICENSE file
  * in the root directory of this software component.
  * If no LICENSE file comes with this software, it is provided AS-IS.
  *
  ******************************************************************************
  */
/* USER CODE END Header */
/* Includes ------------------------------------------------------------------*/
#include "main.h"

/* Private includes ----------------------------------------------------------*/
/* USER CODE BEGIN Includes */
#include "stdbool.h"
#include "string.h"
#include "stdio.h"
#include "stdlib.h"
#include "math.h"
#include "24Cxxx.h"
#include "max7219_lib.h"

/* USER CODE END Includes */

/* Private typedef -----------------------------------------------------------*/
/* USER CODE BEGIN PTD */

/* USER CODE END PTD */

/* Private define ------------------------------------------------------------*/
/* USER CODE BEGIN PD */
void Control_System(void);


/* USER CODE END PD */

/* Private macro -------------------------------------------------------------*/
/* USER CODE BEGIN PM */

/* USER CODE END PM */

/* Private variables ---------------------------------------------------------*/
I2C_HandleTypeDef hi2c1;

SPI_HandleTypeDef hspi1;

TIM_HandleTypeDef htim1;
TIM_HandleTypeDef htim2;

UART_HandleTypeDef huart1;

/* USER CODE BEGIN PV */
#define RX_BUFFER_SIZE 64
#define ENCODER_PULSES_PER_REV  1050
volatile uint8_t flag_10ms;

char rxBuffer[RX_BUFFER_SIZE];
volatile uint8_t rxIndex = 0;
volatile uint8_t dataReceived = 0;
char command;
int values[8];
int speed;
int delayUart = 40;
int counter;
uint16_t pwm_output = 0;
float DT;
uint32_t now;
static uint32_t last_time = 0;
float Output;

float motor_speed = 0;
float Setspeed = 0;
int _div = 0;
int Div = 0;
float Output_PWM = 0;

float SKp = 0.0f;
float SKi = 0.0f;
float SKd = 0.0f;
double SError, SLastError = 0, SIntegral = 0;
float tempKp = 0.0f, tempKi = 0.0f, tempKd = 0.0f;

bool ledstatus;
bool StatusSendData;
int couterTim1;
int timeON = 100;

float WriteDataFloat = 13.5;
float ReadDataFloat;

bool DivTest;
int SpeedTest;
uint32_t CouterTest;
/* USER CODE END PV */

/* Private function prototypes -----------------------------------------------*/
void SystemClock_Config(void);
static void MX_GPIO_Init(void);
static void MX_TIM2_Init(void);
static void MX_TIM1_Init(void);
static void MX_I2C1_Init(void);
static void MX_SPI1_Init(void);
static void MX_USART1_UART_Init(void);
/* USER CODE BEGIN PFP */

/* USER CODE END PFP */

/* Private user code ---------------------------------------------------------*/
/* USER CODE BEGIN 0 */
void RunMotorTest(){
	HAL_GPIO_WritePin(IN1_GPIO_Port, IN1_Pin, DivTest);
	HAL_GPIO_WritePin(IN2_GPIO_Port, IN2_Pin, !DivTest);
	__HAL_TIM_SET_COMPARE(&htim2,TIM_CHANNEL_2, SpeedTest);
}
void BlinkConnectMain(){
	for (int i = 0; i < 4; i++){
		HAL_GPIO_TogglePin(LED_GPIO_Port, LED_Pin);
		HAL_Delay(100);
	}
}

void BlinkLedReadData(){
	if (ledstatus == 1){
		timeON--;
		if (timeON <= 0){
			timeON = 10;
			ledstatus = 0;
		}
	}
	HAL_GPIO_WritePin(LED_GPIO_Port, LED_Pin, !ledstatus);
}

void HAL_GPIO_EXTI_Callback(uint16_t GPIO_Pin){
	if(GPIO_Pin == CH_A_Pin){
		if(HAL_GPIO_ReadPin(GPIOB, CH_B_Pin) == 0){
			counter--;
		}
		else {
			counter++;
		}
	}
}

void SendData() {
    char txBuffer[20];
    snprintf(txBuffer, sizeof(txBuffer), "%d\n\r", (int)Output);
    HAL_UART_Transmit(&huart1, (uint8_t*)txBuffer, strlen(txBuffer), 50);
}

void ReceivedData() {
    Div = _div;

    if (flag_10ms) {
        flag_10ms = 0;
        Control_System();
    }

    if (!dataReceived) return;
    dataReceived = 0;

    rxBuffer[rxIndex] = '\0';

    for (int i = 0; i < rxIndex; i++) {
        if (rxBuffer[i] == '\r' || rxBuffer[i] == '\n') {
            rxBuffer[i] = '\0';
            break;
        }
    }

    if (strcmp((char *)rxBuffer, "CONNECT") == 0) {
			HAL_UART_Transmit(&huart1, (uint8_t*)"OK\n\r", strlen("OK\n\r"), 5);
			char txBuffer[50];
			snprintf(txBuffer, sizeof(txBuffer), "%f %f %f\n\r", SKp, SKi, SKd);
			HAL_UART_Transmit(&huart1, (uint8_t*)txBuffer, strlen(txBuffer), 70);
    }
		else if (strcmp((char *)rxBuffer, "START") == 0) {
      StatusSendData = 1;
    }
		else if (strcmp((char *)rxBuffer, "STOP") == 0) {
      StatusSendData = 0;
			HAL_GPIO_WritePin(LED_GPIO_Port, LED_Pin, 1);
    }
		else if (strchr((char*)rxBuffer, '.') != NULL) {
			sscanf((char*)rxBuffer, "%f %f %f", &tempKp, &tempKi, &tempKd);
			EEPROM_WriteFloat(10, tempKp);
			EEPROM_WriteFloat(20, tempKi);
			EEPROM_WriteFloat(30, tempKd);
			HAL_Delay(100);
    } 
		else {
			speed = atoi((char*)rxBuffer);
			values[0] = speed;
			Setspeed = speed;
    }

    rxIndex = 0;
    memset(rxBuffer, 0, RX_BUFFER_SIZE);
    HAL_UART_Receive_IT(&huart1, (uint8_t *)&rxBuffer[rxIndex++], 1);
}


float Get_Motor_Speed(float dt) {
    if (dt <= 0) {
        return 0;
    }

    int16_t encoder_count;
    if (Div == 0){
    	encoder_count = counter;
    }
    else {
    	encoder_count = (counter * -1);
    }
    static int16_t last_encoder_count = 0;
    int16_t delta_encoder = encoder_count - last_encoder_count;
    last_encoder_count = encoder_count;

    if (abs(delta_encoder) > ENCODER_PULSES_PER_REV * 10) {
        return 0;
    }

    float encoder_scale = 60.0f / ENCODER_PULSES_PER_REV;
    float motor_speed = (delta_encoder * encoder_scale) / dt;


    return motor_speed;
}

float PID_Compute(float setpoint, float measured, float dt) {
    if (dt <= 0) return 0;

    SError = setpoint - measured;
    if (setpoint == 0) {
		SIntegral = 0;
	} else {
		SIntegral += SError * dt;
	    if (SIntegral > 500) SIntegral = 500;
	    if (SIntegral < -500) SIntegral = -500;
	}
    float derivative = (SError - SLastError) / dt;
    derivative = 0.9 * derivative + 0.1 * ((SError - SLastError) / dt);


    float output = (SKp * SError) + (SKi * SIntegral) + (SKd * derivative);
    SLastError = SError;
    Output = output;

    return output;
}

void Motor_Speed_Control(float dt) {
    motor_speed = Get_Motor_Speed(dt);

    float pid_output = PID_Compute(Setspeed, motor_speed, dt);
    if (Setspeed == 0) {
		pwm_output = 0;
	} else {
		if (pid_output >= 0){
			pwm_output = (uint16_t)fabs(pid_output);
		}
		else {
			pwm_output = 0;
		}
	}

    if (pwm_output > 100) pwm_output = 100;

    if (Div == 0) {
        HAL_GPIO_WritePin(IN1_GPIO_Port, IN1_Pin, 1);
        HAL_GPIO_WritePin(IN2_GPIO_Port, IN2_Pin, 0);
    } else {
        HAL_GPIO_WritePin(IN1_GPIO_Port, IN1_Pin, 0);
        HAL_GPIO_WritePin(IN2_GPIO_Port, IN2_Pin, 1);
    }

    __HAL_TIM_SET_COMPARE(&htim2, TIM_CHANNEL_2, pwm_output);
}

void Control_System() {
    now = HAL_GetTick();
    float dt = (now - last_time) / 1000.0;
    DT = dt;
    last_time = now;

    if (dt > 0) {
        Motor_Speed_Control(dt);
    }
}
/* USER CODE END 0 */

/**
  * @brief  The application entry point.
  * @retval int
  */
int main(void)
{
  /* USER CODE BEGIN 1 */

  /* USER CODE END 1 */

  /* MCU Configuration--------------------------------------------------------*/

  /* Reset of all peripherals, Initializes the Flash interface and the Systick. */
  HAL_Init();

  /* USER CODE BEGIN Init */

  /* USER CODE END Init */

  /* Configure the system clock */
  SystemClock_Config();

  /* USER CODE BEGIN SysInit */

  /* USER CODE END SysInit */

  /* Initialize all configured peripherals */
  MX_GPIO_Init();
  MX_TIM2_Init();
  MX_TIM1_Init();
  MX_I2C1_Init();
  MX_SPI1_Init();
  MX_USART1_UART_Init();
  /* USER CODE BEGIN 2 */
	HAL_TIM_Base_Start_IT(&htim1);
	HAL_TIM_PWM_Start(&htim2, TIM_CHANNEL_2);
	BlinkConnectMain();
	EEPROM_Init();
	max7219_Init();
	if (EEPROM_Init() == HAL_OK) {
	  for (int i = 0; i < 4; i++){
		  HAL_GPIO_TogglePin(LED_GPIO_Port, LED_Pin);
		  HAL_Delay(100);
	  }
		/*
		EEPROM_WriteFloat(10, tempKp);
		EEPROM_WriteFloat(20, tempKi);
		EEPROM_WriteFloat(30, tempKd);
		//EEPROM_WriteFloat(0, WriteDataFloat);
		HAL_Delay(100);
		*/

  } else {

	  HAL_GPIO_WritePin(GPIOC, LED_Pin, 1);

  }
	
	EEPROM_ReadFloat(10, &SKp);
	EEPROM_ReadFloat(20, &SKi);
	EEPROM_ReadFloat(30, &SKd);
	/*
	char txBuffer[20];
	snprintf(txBuffer, sizeof(txBuffer), "%f %f %f\n\r", SKp, SKi, SKd);
	HAL_UART_Transmit(&huart1, (uint8_t*)txBuffer, strlen(txBuffer), 70);
	*/
	HAL_UART_Receive_IT(&huart1, (uint8_t *)&rxBuffer[rxIndex++], 1);

  /* USER CODE END 2 */

  /* Infinite loop */
  /* USER CODE BEGIN WHILE */
  while (1)
  {
    /* USER CODE END WHILE */

    /* USER CODE BEGIN 3 */
  }
  /* USER CODE END 3 */
}

/**
  * @brief System Clock Configuration
  * @retval None
  */
void SystemClock_Config(void)
{
  RCC_OscInitTypeDef RCC_OscInitStruct = {0};
  RCC_ClkInitTypeDef RCC_ClkInitStruct = {0};

  /** Initializes the RCC Oscillators according to the specified parameters
  * in the RCC_OscInitTypeDef structure.
  */
  RCC_OscInitStruct.OscillatorType = RCC_OSCILLATORTYPE_HSE;
  RCC_OscInitStruct.HSEState = RCC_HSE_ON;
  RCC_OscInitStruct.HSEPredivValue = RCC_HSE_PREDIV_DIV1;
  RCC_OscInitStruct.HSIState = RCC_HSI_ON;
  RCC_OscInitStruct.PLL.PLLState = RCC_PLL_ON;
  RCC_OscInitStruct.PLL.PLLSource = RCC_PLLSOURCE_HSE;
  RCC_OscInitStruct.PLL.PLLMUL = RCC_PLL_MUL9;
  if (HAL_RCC_OscConfig(&RCC_OscInitStruct) != HAL_OK)
  {
    Error_Handler();
  }

  /** Initializes the CPU, AHB and APB buses clocks
  */
  RCC_ClkInitStruct.ClockType = RCC_CLOCKTYPE_HCLK|RCC_CLOCKTYPE_SYSCLK
                              |RCC_CLOCKTYPE_PCLK1|RCC_CLOCKTYPE_PCLK2;
  RCC_ClkInitStruct.SYSCLKSource = RCC_SYSCLKSOURCE_PLLCLK;
  RCC_ClkInitStruct.AHBCLKDivider = RCC_SYSCLK_DIV1;
  RCC_ClkInitStruct.APB1CLKDivider = RCC_HCLK_DIV2;
  RCC_ClkInitStruct.APB2CLKDivider = RCC_HCLK_DIV1;

  if (HAL_RCC_ClockConfig(&RCC_ClkInitStruct, FLASH_LATENCY_2) != HAL_OK)
  {
    Error_Handler();
  }
}

/**
  * @brief I2C1 Initialization Function
  * @param None
  * @retval None
  */
static void MX_I2C1_Init(void)
{

  /* USER CODE BEGIN I2C1_Init 0 */

  /* USER CODE END I2C1_Init 0 */

  /* USER CODE BEGIN I2C1_Init 1 */

  /* USER CODE END I2C1_Init 1 */
  hi2c1.Instance = I2C1;
  hi2c1.Init.ClockSpeed = 400000;
  hi2c1.Init.DutyCycle = I2C_DUTYCYCLE_2;
  hi2c1.Init.OwnAddress1 = 0;
  hi2c1.Init.AddressingMode = I2C_ADDRESSINGMODE_7BIT;
  hi2c1.Init.DualAddressMode = I2C_DUALADDRESS_DISABLE;
  hi2c1.Init.OwnAddress2 = 0;
  hi2c1.Init.GeneralCallMode = I2C_GENERALCALL_DISABLE;
  hi2c1.Init.NoStretchMode = I2C_NOSTRETCH_DISABLE;
  if (HAL_I2C_Init(&hi2c1) != HAL_OK)
  {
    Error_Handler();
  }
  /* USER CODE BEGIN I2C1_Init 2 */

  /* USER CODE END I2C1_Init 2 */

}

/**
  * @brief SPI1 Initialization Function
  * @param None
  * @retval None
  */
static void MX_SPI1_Init(void)
{

  /* USER CODE BEGIN SPI1_Init 0 */

  /* USER CODE END SPI1_Init 0 */

  /* USER CODE BEGIN SPI1_Init 1 */

  /* USER CODE END SPI1_Init 1 */
  /* SPI1 parameter configuration*/
  hspi1.Instance = SPI1;
  hspi1.Init.Mode = SPI_MODE_MASTER;
  hspi1.Init.Direction = SPI_DIRECTION_2LINES;
  hspi1.Init.DataSize = SPI_DATASIZE_8BIT;
  hspi1.Init.CLKPolarity = SPI_POLARITY_LOW;
  hspi1.Init.CLKPhase = SPI_PHASE_1EDGE;
  hspi1.Init.NSS = SPI_NSS_SOFT;
  hspi1.Init.BaudRatePrescaler = SPI_BAUDRATEPRESCALER_8;
  hspi1.Init.FirstBit = SPI_FIRSTBIT_MSB;
  hspi1.Init.TIMode = SPI_TIMODE_DISABLE;
  hspi1.Init.CRCCalculation = SPI_CRCCALCULATION_DISABLE;
  hspi1.Init.CRCPolynomial = 10;
  if (HAL_SPI_Init(&hspi1) != HAL_OK)
  {
    Error_Handler();
  }
  /* USER CODE BEGIN SPI1_Init 2 */

  /* USER CODE END SPI1_Init 2 */

}

/**
  * @brief TIM1 Initialization Function
  * @param None
  * @retval None
  */
static void MX_TIM1_Init(void)
{

  /* USER CODE BEGIN TIM1_Init 0 */

  /* USER CODE END TIM1_Init 0 */

  TIM_ClockConfigTypeDef sClockSourceConfig = {0};
  TIM_MasterConfigTypeDef sMasterConfig = {0};

  /* USER CODE BEGIN TIM1_Init 1 */

  /* USER CODE END TIM1_Init 1 */
  htim1.Instance = TIM1;
  htim1.Init.Prescaler = 7199;
  htim1.Init.CounterMode = TIM_COUNTERMODE_UP;
  htim1.Init.Period = 999;
  htim1.Init.ClockDivision = TIM_CLOCKDIVISION_DIV1;
  htim1.Init.RepetitionCounter = 0;
  htim1.Init.AutoReloadPreload = TIM_AUTORELOAD_PRELOAD_DISABLE;
  if (HAL_TIM_Base_Init(&htim1) != HAL_OK)
  {
    Error_Handler();
  }
  sClockSourceConfig.ClockSource = TIM_CLOCKSOURCE_INTERNAL;
  if (HAL_TIM_ConfigClockSource(&htim1, &sClockSourceConfig) != HAL_OK)
  {
    Error_Handler();
  }
  sMasterConfig.MasterOutputTrigger = TIM_TRGO_RESET;
  sMasterConfig.MasterSlaveMode = TIM_MASTERSLAVEMODE_DISABLE;
  if (HAL_TIMEx_MasterConfigSynchronization(&htim1, &sMasterConfig) != HAL_OK)
  {
    Error_Handler();
  }
  /* USER CODE BEGIN TIM1_Init 2 */

  /* USER CODE END TIM1_Init 2 */

}

/**
  * @brief TIM2 Initialization Function
  * @param None
  * @retval None
  */
static void MX_TIM2_Init(void)
{

  /* USER CODE BEGIN TIM2_Init 0 */

  /* USER CODE END TIM2_Init 0 */

  TIM_ClockConfigTypeDef sClockSourceConfig = {0};
  TIM_MasterConfigTypeDef sMasterConfig = {0};
  TIM_OC_InitTypeDef sConfigOC = {0};

  /* USER CODE BEGIN TIM2_Init 1 */

  /* USER CODE END TIM2_Init 1 */
  htim2.Instance = TIM2;
  htim2.Init.Prescaler = 71;
  htim2.Init.CounterMode = TIM_COUNTERMODE_UP;
  htim2.Init.Period = 99;
  htim2.Init.ClockDivision = TIM_CLOCKDIVISION_DIV1;
  htim2.Init.AutoReloadPreload = TIM_AUTORELOAD_PRELOAD_DISABLE;
  if (HAL_TIM_Base_Init(&htim2) != HAL_OK)
  {
    Error_Handler();
  }
  sClockSourceConfig.ClockSource = TIM_CLOCKSOURCE_INTERNAL;
  if (HAL_TIM_ConfigClockSource(&htim2, &sClockSourceConfig) != HAL_OK)
  {
    Error_Handler();
  }
  if (HAL_TIM_PWM_Init(&htim2) != HAL_OK)
  {
    Error_Handler();
  }
  sMasterConfig.MasterOutputTrigger = TIM_TRGO_RESET;
  sMasterConfig.MasterSlaveMode = TIM_MASTERSLAVEMODE_DISABLE;
  if (HAL_TIMEx_MasterConfigSynchronization(&htim2, &sMasterConfig) != HAL_OK)
  {
    Error_Handler();
  }
  sConfigOC.OCMode = TIM_OCMODE_PWM1;
  sConfigOC.Pulse = 0;
  sConfigOC.OCPolarity = TIM_OCPOLARITY_HIGH;
  sConfigOC.OCFastMode = TIM_OCFAST_DISABLE;
  if (HAL_TIM_PWM_ConfigChannel(&htim2, &sConfigOC, TIM_CHANNEL_2) != HAL_OK)
  {
    Error_Handler();
  }
  /* USER CODE BEGIN TIM2_Init 2 */

  /* USER CODE END TIM2_Init 2 */
  HAL_TIM_MspPostInit(&htim2);

}

/**
  * @brief USART1 Initialization Function
  * @param None
  * @retval None
  */
static void MX_USART1_UART_Init(void)
{

  /* USER CODE BEGIN USART1_Init 0 */

  /* USER CODE END USART1_Init 0 */

  /* USER CODE BEGIN USART1_Init 1 */

  /* USER CODE END USART1_Init 1 */
  huart1.Instance = USART1;
  huart1.Init.BaudRate = 115200;
  huart1.Init.WordLength = UART_WORDLENGTH_8B;
  huart1.Init.StopBits = UART_STOPBITS_1;
  huart1.Init.Parity = UART_PARITY_NONE;
  huart1.Init.Mode = UART_MODE_TX_RX;
  huart1.Init.HwFlowCtl = UART_HWCONTROL_NONE;
  huart1.Init.OverSampling = UART_OVERSAMPLING_16;
  if (HAL_UART_Init(&huart1) != HAL_OK)
  {
    Error_Handler();
  }
  /* USER CODE BEGIN USART1_Init 2 */

  /* USER CODE END USART1_Init 2 */

}

/**
  * @brief GPIO Initialization Function
  * @param None
  * @retval None
  */
static void MX_GPIO_Init(void)
{
  GPIO_InitTypeDef GPIO_InitStruct = {0};
/* USER CODE BEGIN MX_GPIO_Init_1 */
/* USER CODE END MX_GPIO_Init_1 */

  /* GPIO Ports Clock Enable */
  __HAL_RCC_GPIOC_CLK_ENABLE();
  __HAL_RCC_GPIOD_CLK_ENABLE();
  __HAL_RCC_GPIOA_CLK_ENABLE();
  __HAL_RCC_GPIOB_CLK_ENABLE();

  /*Configure GPIO pin Output Level */
  HAL_GPIO_WritePin(LED_GPIO_Port, LED_Pin, GPIO_PIN_SET);

  /*Configure GPIO pin Output Level */
  HAL_GPIO_WritePin(CS_GPIO_Port, CS_Pin, GPIO_PIN_RESET);

  /*Configure GPIO pin Output Level */
  HAL_GPIO_WritePin(GPIOB, IN1_Pin|IN2_Pin, GPIO_PIN_RESET);

  /*Configure GPIO pin : LED_Pin */
  GPIO_InitStruct.Pin = LED_Pin;
  GPIO_InitStruct.Mode = GPIO_MODE_OUTPUT_PP;
  GPIO_InitStruct.Pull = GPIO_NOPULL;
  GPIO_InitStruct.Speed = GPIO_SPEED_FREQ_LOW;
  HAL_GPIO_Init(LED_GPIO_Port, &GPIO_InitStruct);

  /*Configure GPIO pin : CS_Pin */
  GPIO_InitStruct.Pin = CS_Pin;
  GPIO_InitStruct.Mode = GPIO_MODE_OUTPUT_PP;
  GPIO_InitStruct.Pull = GPIO_NOPULL;
  GPIO_InitStruct.Speed = GPIO_SPEED_FREQ_LOW;
  HAL_GPIO_Init(CS_GPIO_Port, &GPIO_InitStruct);

  /*Configure GPIO pins : IN1_Pin IN2_Pin */
  GPIO_InitStruct.Pin = IN1_Pin|IN2_Pin;
  GPIO_InitStruct.Mode = GPIO_MODE_OUTPUT_PP;
  GPIO_InitStruct.Pull = GPIO_NOPULL;
  GPIO_InitStruct.Speed = GPIO_SPEED_FREQ_LOW;
  HAL_GPIO_Init(GPIOB, &GPIO_InitStruct);

  /*Configure GPIO pin : CH_A_Pin */
  GPIO_InitStruct.Pin = CH_A_Pin;
  GPIO_InitStruct.Mode = GPIO_MODE_IT_RISING;
  GPIO_InitStruct.Pull = GPIO_PULLUP;
  HAL_GPIO_Init(CH_A_GPIO_Port, &GPIO_InitStruct);

  /*Configure GPIO pin : CH_B_Pin */
  GPIO_InitStruct.Pin = CH_B_Pin;
  GPIO_InitStruct.Mode = GPIO_MODE_INPUT;
  GPIO_InitStruct.Pull = GPIO_PULLUP;
  HAL_GPIO_Init(CH_B_GPIO_Port, &GPIO_InitStruct);

  /* EXTI interrupt init*/
  HAL_NVIC_SetPriority(EXTI15_10_IRQn, 0, 0);
  HAL_NVIC_EnableIRQ(EXTI15_10_IRQn);

/* USER CODE BEGIN MX_GPIO_Init_2 */
/* USER CODE END MX_GPIO_Init_2 */
}

/* USER CODE BEGIN 4 */
void HAL_TIM_PeriodElapsedCallback(TIM_HandleTypeDef *htim)
{
	if (htim->Instance == TIM1)
	{
		CouterTest++;
		if (CouterTest < 0){
			CouterTest = 0;
		}
		if (StatusSendData == 1){
			HAL_GPIO_TogglePin(LED_GPIO_Port, LED_Pin);
			char txBuffer[20];
			snprintf(txBuffer, sizeof(txBuffer), "%d\n\r", (int)speed);
			HAL_UART_Transmit(&huart1, (uint8_t*)txBuffer, strlen(txBuffer), 50);
		}
	}
}


void HAL_UART_RxCpltCallback(UART_HandleTypeDef *huart) {
    if (huart->Instance == USART1) {
        if (rxBuffer[rxIndex - 1] == '\n') {
            dataReceived = 1;
            ledstatus = 1;
        } else {
            HAL_UART_Receive_IT(&huart1, (uint8_t *)&rxBuffer[rxIndex++], 1);
        }
    }
}


/* USER CODE END 4 */

/**
  * @brief  This function is executed in case of error occurrence.
  * @retval None
  */
void Error_Handler(void)
{
  /* USER CODE BEGIN Error_Handler_Debug */
  /* User can add his own implementation to report the HAL error return state */
  __disable_irq();
  while (1)
  {
  }
  /* USER CODE END Error_Handler_Debug */
}

#ifdef  USE_FULL_ASSERT
/**
  * @brief  Reports the name of the source file and the source line number
  *         where the assert_param error has occurred.
  * @param  file: pointer to the source file name
  * @param  line: assert_param error line source number
  * @retval None
  */
void assert_failed(uint8_t *file, uint32_t line)
{
  /* USER CODE BEGIN 6 */
  /* User can add his own implementation to report the file name and line number,
     ex: printf("Wrong parameters value: file %s on line %d\r\n", file, line) */
  /* USER CODE END 6 */
}
#endif /* USE_FULL_ASSERT */
