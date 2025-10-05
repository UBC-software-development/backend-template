pipeline {
  agent any
  environment {
    REGISTRY_HOST = credentials('docker-registry-host')
    REGISTRY_HOST_REMOTE = credentials('docker-registry-domain')
    JENKINS_SERVER = credentials('jenkins-server')
    GIT_REPO_NAME = env.GIT_URL.replaceFirst(/^.*\/([^\/]+?).git$/, '$1').toLowerCase().trim()
    COMPOSE_PROJECT_NAME = ''
    SLACK_CHANNEL = ''
  }

  stages {
    stage('Build') {
      parallel {
        stage('Prod') {
          when {
            allOf {
              not {
                changeRequest()
              }
              anyOf {
                branch 'main'
                branch 'master'
              }
            }
          }

          environment {
            ENV_FILE = '.production.env'

            LOKI = credentials('LOKI')
            DOCKER = credentials('DOCKER')
            
            DB_NAME = ''
            DB = credentials('')

            DOMAIN = ''
          }

          steps {
            sh """
              touch ${ENV_FILE}
              touch .docker_password
              truncate -s 0 ${ENV_FILE}
              truncate -s 0 .docker_password

              echo ${DOCKER_PSW} > .docker_password

              echo COMPOSE_PROJECT_NAME=production-${COMPOSE_PROJECT_NAME} >> ${ENV_FILE}

              echo GIT_REPO_NAME=${GIT_REPO_NAME} >> ${ENV_FILE}
              echo REGISTRY_HOST_REMOTE=${REGISTRY_HOST_REMOTE} >> ${ENV_FILE}
              echo BRANCH_NAME=${BRANCH_NAME} >> ${ENV_FILE}

              echo LOKI_USR=${LOKI_USR} >> ${ENV_FILE}
              echo LOKI_PSW=${LOKI_PSW} >> ${ENV_FILE}

              echo DOMAIN=${DOMAIN} >> ${ENV_FILE}
              
              echo DB_USERNAME=${DB_NAME} >> ${ENV_FILE}
              echo DB_PASSWORD=${DB_PSW} >> ${ENV_FILE}
              echo DB_NAME=${DB_USR} >> ${ENV_FILE}
              
              COMPOSE_PROJECT_NAME=production-${COMPOSE_PROJECT_NAME} docker-compose --env-file ${ENV_FILE} build
              COMPOSE_PROJECT_NAME=production-${COMPOSE_PROJECT_NAME} docker-compose --env-file ${ENV_FILE} push
            """
          }
        }

        stage('Stage') {
          when {
            allOf {
              not {
                changeRequest()
              }
              anyOf {
                branch 'stage'
              }
            }
          }

          environment {
            ENV_FILE = '.stage.env'

            DB_NAME = '' 
            DB_USERNAME = ''
            DB_PASSWORD = ''
          }

          steps {
            sh """
              touch ${ENV_FILE}
              truncate -s 0 ${ENV_FILE}

              echo COMPOSE_PROJECT_NAME=stage-${COMPOSE_PROJECT_NAME} >> ${ENV_FILE}

              echo DB_USERNAME=${DB_USERNAME} >> ${ENV_FILE}
              echo DB_PASSWORD=${DB_PASSWORD} >> ${ENV_FILE}
              echo DB_NAME=${DB_NAME} >> ${ENV_FILE}

              COMPOSE_PROJECT_NAME=stage-${COMPOSE_PROJECT_NAME} docker-compose -f docker-compose.stage.yml --env-file ${ENV_FILE} build
              COMPOSE_PROJECT_NAME=stage-${COMPOSE_PROJECT_NAME} docker-compose -f docker-compose.stage.yml --env-file ${ENV_FILE} push
            """
          }
        }

        stage('Dev') {
          when {
            allOf {
              not {
                changeRequest()
              }
              anyOf {
                branch 'dev'
                branch 'development'
              }
            }
          }

          environment {
            ENV_FILE = '.development.env'

            DB_NAME = '' 
            DB_USERNAME = ''
            DB_PASSWORD = ''
          }

          steps {
            sh """
              touch ${ENV_FILE}
              truncate -s 0 ${ENV_FILE}

              echo COMPOSE_PROJECT_NAME=development-${COMPOSE_PROJECT_NAME} >> ${ENV_FILE}

              echo DB_USERNAME=${DB_USERNAME} >> ${ENV_FILE}
              echo DB_PASSWORD=${DB_PASSWORD} >> ${ENV_FILE}
              echo DB_NAME=${DB_NAME} >> ${ENV_FILE}

              COMPOSE_PROJECT_NAME=development-${COMPOSE_PROJECT_NAME} docker-compose --env-file ${ENV_FILE} build
              COMPOSE_PROJECT_NAME=development-${COMPOSE_PROJECT_NAME} docker-compose --env-file ${ENV_FILE} push
            """
          }
        }
      }
    }

    stage('Start') {
      parallel {
        stage('Prod') {
          when {
            allOf {
              not {
                changeRequest()
              }
              anyOf {
                branch 'master'
                branch 'main'
              }
            }
          }

          stages {
            stage('Approve') {
              input {
                message 'Deploy this build?'
                ok 'Yes'
                submitter ''
              }

              environment {
                ENV_FILE = '.production.env'

                DOCKER = credentials('DOCKER')
            
                SSH_PROFILE = ''
                FOLDER = 'backend'

                PUBLIC_URL = 'https://domain/api'
              }

              steps {
                sh """
                  ssh -o UserKnownHostsFile=/dev/null -o StrictHostKeyChecking=no ${SSH_PROFILE} bash -c "'
                    mkdir -p ${FOLDER}
                  '"

                  scp -o UserKnownHostsFile=/dev/null -o StrictHostKeyChecking=no docker-compose.prod.yml ${SSH_PROFILE}:${FOLDER}
                  scp -o UserKnownHostsFile=/dev/null -o StrictHostKeyChecking=no .docker_password ${SSH_PROFILE}:${FOLDER}
                  scp -o UserKnownHostsFile=/dev/null -o StrictHostKeyChecking=no ${ENV_FILE} ${SSH_PROFILE}:${FOLDER}


                  ssh -o UserKnownHostsFile=/dev/null -o StrictHostKeyChecking=no ${SSH_PROFILE} \
                    bash -c "'
                      cd ${FOLDER}

                      cat .docker_password | docker login ${REGISTRY_HOST_REMOTE} -u ${DOCKER_USR} --password-stdin

                      COMPOSE_PROJECT_NAME=production-${COMPOSE_PROJECT_NAME} docker compose -f docker-compose.prod.yml --env-file ${ENV_FILE} pull
                      COMPOSE_PROJECT_NAME=production-${COMPOSE_PROJECT_NAME} docker compose -f docker-compose.prod.yml --env-file ${ENV_FILE} up -d
                    '"

                  rm .docker_password
                  rm ${ENV_FILE}
                """
                slackSend channel: env.SLACK_CHANNEL, color: "good", message: "Build for ${GIT_REPO_NAME}/${BRANCH_NAME} is successfull: ${PUBLIC_URL}"
              }
            }
          }
        }

        stage('Stage') {
          when {
            allOf {
              not {
                changeRequest()
              }
              anyOf {
                branch 'stage'
              }
            }
          }

          environment {
            ENV_FILE = '.stage.env'

            PUBLIC_URL = 'https://domain-stage.unistory.app/api/swagger'
          }

          steps {
            script {
              sh """
                COMPOSE_PROJECT_NAME=stage-${COMPOSE_PROJECT_NAME} docker-compose -f docker-compose.stage.yml --env-file ${ENV_FILE} down || true
                COMPOSE_PROJECT_NAME=stage-${COMPOSE_PROJECT_NAME} docker-compose -f docker-compose.stage.yml --env-file ${ENV_FILE} up -d
              """
            }
            slackSend channel: env.SLACK_CHANNEL, color: "good", message: "Build for ${GIT_REPO_NAME}/${BRANCH_NAME} is successfull: ${PUBLIC_URL}"
          }
        }

        stage('Dev') {
          when {
            allOf {
              not {
                changeRequest()
              }
              anyOf {
                branch 'development'
                branch 'dev'
              }
            }
          }

          environment {
            ENV_FILE = '.development.env'

            PUBLIC_URL = 'https://domain-dev.unistory.app/api/swagger'
          }

          steps {
            script {
              sh """
                COMPOSE_PROJECT_NAME=development-${COMPOSE_PROJECT_NAME} docker-compose --env-file ${ENV_FILE} down || true
                COMPOSE_PROJECT_NAME=development-${COMPOSE_PROJECT_NAME} docker-compose --env-file ${ENV_FILE} up -d
              """
            }
            slackSend channel: env.SLACK_CHANNEL, color: "good", message: "Build for ${GIT_REPO_NAME}/${BRANCH_NAME} is successfull: ${PUBLIC_URL}"
          }
        }
      }
    }
  }

  post {
    failure {
      script {
        if (
          env.BRANCH_NAME == "development" ||
          env.BRANCH_NAME == "dev" ||
          env.BRANCH_NAME == "stage" ||
          env.BRANCH_NAME == "master" ||
          env.BRANCH_NAME == "main"
        ) {
          notify_slack('Build failure')
        }
      }
    }
  }
}
